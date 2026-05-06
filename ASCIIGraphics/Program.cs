using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.CursorVisible = false;
        double A = 0, B = 0;
        char[] chars = { '.', ',', '-', '~', ':', ';', '=', '!', '*', '#', '$', '@' };

        while (true)
        {
            char[, ] output = new char[22, 80];
            double[, ] zbuffer = new double[22, 80];

            for (int i = 0; i < 22; i++)
                for (int j = 0; j < 80; j++)
                {
                    output[i, j] = ' ';
                    zbuffer[i, j] = 0;
                }

            for (double theta = 0; theta < 2 * Math.PI; theta += 0.07)
            {
                for (double phi = 0; phi < 2 * Math.PI; phi += 0.02)
                {
                    double sinTheta = Math.Sin(theta);
                    double cosTheta = Math.Cos(theta);
                    double sinPhi = Math.Sin(phi);
                    double cosPhi = Math.Cos(phi);
                    double sinA = Math.Sin(A);
                    double cosA = Math.Cos(A);
                    double sinB = Math.Sin(B);
                    double cosB = Math.Cos(B);

                    double circlex = R2 + R1 * cosTheta;
                    double circley = R1 * sinTheta;

                    double x = circlex * (cosB * cosPhi + sinA * sinB * sinPhi) - circley * cosA * sinB;
                    double y = circlex * (sinB * cosPhi - sinA * cosB * sinPhi) + circley * cosA * cosB;
                    double z = K2 + cosA * circlex * sinPhi + circley * sinA;
                    double ooz = 1 / z;

                    int xp = (int)(40 + K1 * ooz * x);
                    int yp = (int)(11 + K1 * ooz * y * 0.5);

                    double L = cosPhi * cosTheta * sinB - cosA * cosTheta * sinPhi - sinA * sinTheta + cosB * (cosA * sinTheta - cosTheta * sinA * sinPhi);

                    if (L > 0 && xp >= 0 && xp < 80 && yp >= 0 && yp < 22)
                    {
                        if (ooz > zbuffer[yp, xp])
                        {
                            zbuffer[yp, xp] = ooz;
                            int luminance_index = (int)(L * 8);
                            output[yp, xp] = chars[Math.Min(luminance_index, chars.Length - 1)];
                        }
                    }
                }
            }

            Console.SetCursorPosition(0, 0);
            for (int i = 0; i < 22; i++)
            {
                for (int j = 0; j < 80; j++)
                {
                    Console.Write(output[i, j]);
                }
                Console.WriteLine();
            }

            A += 0.04;
            B += 0.02;
            Thread.Sleep(30);
        }
    }

    const double R1 = 1;
    const double R2 = 2;
    const double K1 = 30;
    const double K2 = 5;
}
