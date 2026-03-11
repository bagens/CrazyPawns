using UnityEngine;

public class SocketManager : MonoBehaviour
{
    public static SocketManager Instance;

    private Socket firstSelected = null; // первый выбранный сокет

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
        // Если первый сокет еще не выбран
        if (firstSelected == null)
        {
            firstSelected = s;
        }
        else
        {
            // Проверяем, что второй сокет не из той же пешки
            if (s.parentPawn != firstSelected.parentPawn)
            {
                // Создаём соединение
                Connection.CreateConnection(firstSelected, s);
            }

            // Сбрасываем первый выбор для следующей линии
            firstSelected = null;
        }
    }
}