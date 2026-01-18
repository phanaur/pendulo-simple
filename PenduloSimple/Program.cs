using Raylib_cs;
using System;
using System.Numerics;

class Program
{
    // Movemos la estructura fuera del método Main
    private struct Pendulo
    {
        public float Angulo;
        public float Omega;
        public bool Arrastrando;
    }

    public static void Main(string[] args)
    {
        const float g = 500.0f;
        const float l = 200.0f;
        const int width = 800;
        const int height = 600;
        const float friccion = 0.998f; // 0 nada: 1 fricción total

        Raylib.InitWindow(width, height, "Física - Péndulo simple");
        Raylib.SetTargetFPS(60);

        // Inicializamos el péndulo. Convertimos 45 grados a radianes para las funciones trigonométricas.
        Pendulo pendulo = new Pendulo
        {
            Angulo = 45 * MathF.PI / 180,
            Omega = 0,
            Arrastrando = false
        };
        Vector2 origen = new Vector2(width / 2, 100);
        Vector2 horizIni = new Vector2(origen.X - 50, origen.Y);
        Vector2 horizFin = new Vector2(origen.X + 50, origen.Y);
        Vector2 penduloPos = Vector2.Zero;

        float anguloAnterior = pendulo.Angulo;

        // Registro de posiciones para la traza
        Queue<Vector2> traza = new Queue<Vector2>();
        const int longitudTraza = 100; // últimas 100 posiciones

        while (!Raylib.WindowShouldClose())
        {
            float dt = Raylib.GetFrameTime();
            Vector2 mousePos = Raylib.GetMousePosition();

            // Calcular posición de la masa
            penduloPos = origen + new Vector2(
                l * MathF.Sin(pendulo.Angulo),
                l * MathF.Cos(pendulo.Angulo)
                );
            // Añadir posición actual a la traza
            traza.Enqueue(penduloPos);
            if (traza.Count > longitudTraza)
                traza.Dequeue();

            // Detectar tecla R para resetear
            if (Raylib.IsKeyPressed(KeyboardKey.R))
            {
                pendulo.Angulo = 0; // Vertical
                pendulo.Omega = 0;  // Sin velocidad
                pendulo.Arrastrando = false; // Por si estaba arrastrando
            }

            // Detectar click
            if (Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                float distancia = Vector2.Distance(mousePos, penduloPos);
                if (distancia <= 10.0f) // Radio de la masa
                {
                    pendulo.Arrastrando = true;
                }
            }

            // Arrastrando
            if (pendulo.Arrastrando)
            {
                // Guardar ángulo anterior
                anguloAnterior = pendulo.Angulo;

                // Calcular ángulo actual
                Vector2 delta = mousePos - origen;
                pendulo.Angulo = MathF.Atan2(delta.X, delta.Y);

                // Soltar
                if (Raylib.IsMouseButtonReleased(MouseButton.Left))
                {
                    pendulo.Arrastrando = false;

                    // Omega en función de los dos últimos ángulos
                    float nuevaOmega = (pendulo.Angulo - anguloAnterior) / dt;
                    pendulo.Omega = pendulo.Omega * 0.7f + nuevaOmega * 0.3f;
                }

            }
            else
            {
                // Física
                // pendulo.Angulo = 45; // Eliminado: esto reiniciaba la posición en cada frame

                float alpha = -(g / l) * MathF.Sin(pendulo.Angulo); // aceleración angular
                pendulo.Omega += alpha * dt; // velocidad angular (acumulamos la aceleración)
                pendulo.Omega *= MathF.Pow(friccion, dt); // fricción
                pendulo.Angulo += pendulo.Omega * dt; // posición angular (acumulamos la velocidad)
            }




            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);
            
            // Dibujamos el péndulo
            Raylib.DrawLineEx(horizIni, horizFin, 2.0f, Color.White);
            Raylib.DrawLineEx(origen, penduloPos, 5.0f, Color.White);
            Raylib.DrawCircleV(origen, 3.0f, Color.Green);

            // Dibujar la traza
            Vector2[] trazaArray = traza.ToArray();
            for (int i = 0; i < trazaArray.Length; i++)
            {
                // transparencia creciente para lo más reciente
                float alpha = (float)i / trazaArray.Length;
                int alphaValue = (int)(alpha * 150); // no puede ser byte porque Color solo acepta int

                Color colorTraza = new Color(255, 100, 100, alphaValue); // rojo semitransparente
                Raylib.DrawCircleV(trazaArray[i], 2.0f, colorTraza);
            }

            // Cambia color si se arrastra
            Color colorMasa = pendulo.Arrastrando ? Color.Yellow : Color.Red;
            Raylib.DrawCircleV(penduloPos, 10.0f, colorMasa);

            string texto = pendulo.Arrastrando ? "Arrastrando..." : "Click y arrastra | R: Reset";
            Raylib.DrawText(texto, 10, 10, 20, Color.White);

            Raylib.EndDrawing(); // Faltaba cerrar el dibujo
        }

        Raylib.CloseWindow();
    }
}
