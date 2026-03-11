using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SocketManager : MonoBehaviour
{
    public static SocketManager Instance;

    private Socket firstSelected = null; 
    private Dictionary<Socket, Color> originalColors = new Dictionary<Socket, Color>();
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    // Вызывается сокетом при клике
    public void SelectSocket(Socket s)
    {
        if (s == null) return;

        // если кликнули на уже выбранный сокет — снимаем выделение
        if (firstSelected == s)
        {
            HighlightSocket(s, false);
            firstSelected = null;
            return;
        }

        // выделяем текущий сокет
        HighlightSocket(s, true);

        if (firstSelected == null)
        {
            firstSelected = s; // это первый выбранный сокет
        }
        else
        {
            // второй выбранный сокет — проверяем родителя
            if (s.parentPawn != firstSelected.parentPawn)
            {
                // создаём соединение
                Connection.CreateConnection(firstSelected, s);
            }

            // снимаем подсветку первого и второго
            HighlightSocket(firstSelected, false);
            HighlightSocket(s, false);

            // сбрасываем выбор
            firstSelected = null;
        }
    }

   void HighlightSocket(Socket s, bool highlight)
    {
        Renderer r = s.GetComponent<Renderer>();
        if (r == null) return;

        if (highlight)
        {
            // сохраняем исходный цвет, если ещё не сохраняли
            if (!originalColors.ContainsKey(s))
                originalColors[s] = r.material.color;

            r.material.color = Color.yellow; // подсветка
        }
        else
        {
            // восстанавливаем исходный цвет
            if (originalColors.ContainsKey(s))
                r.material.color = originalColors[s];
        }
    }

}