using System;
namespace Tetris { 
public class GameGrade
{
    private readonly int[,] grade;
    public int Linhas { get; }
    public int Colunas { get; }

    public int this [int l, int c ]
    {
        get => grade[l, c];
        set => grade[l, c] = value;
    }

    private GameGrade (int linhas, int colunas)
    {
        Linhas = linhas;
        Colunas = colunas;
        grade = new int [linhas, colunas];
    }

    public bool EstaDentro (int l, int c)
    {
        return l >= 0 && l < Linhas && c >= 0 && c < Colunas;
    }

    public bool EstaVazio (int l, int c)
    {
        return EstaDentro(l, c) && grade[l, c] == 0;
    }

    public bool LinhaEstaCheia (int l)
    {
        for (int c = 0; c < Colunas; c++)
        {
            if (grade[l, c] == 0)
            {
                return false;
            }
        }
        return true;
    }

    public bool LinhaEstaVazia (int l)
    {
        for (int c = 0; c< Colunas; c++)
        {
            if (grade[l, c] != 0)
            {
                return false;
            }
        }
        return true;
    }

    private void LimparLinha (int l)
    {
        for (int c = 0; c < Colunas; c++)
        {
            grade[l, c] = 0;
        }
    }

    private void MoverLinha (int l, int numLinhas)
    {
        for (int c = 0; c < Colunas; c++)
        {
            grade[l + numLinhas, c] = grade[l, c];
            grade[l, c] = 0;
        }
    }
    public int LimparLinhaCheia ()
    {
        int limpo = 0;

        for (int l = Linhas - 1; l >= 0; l--)
        {
            if (LinhaEstaCheia(l))
            {
                LimparLinha(l);
                limpo++;
            }
            else if (limpo > 0)
            {
                MoverLinha(l, limpo);
            }
        }
        return limpo;
    }
}
}
