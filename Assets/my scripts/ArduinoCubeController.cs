using System.IO.Ports;
using UnityEngine;

public class ArduinoCubeController : MonoBehaviour
{
    SerialPort serialPort;
    public float moveSpeed = 2f;

    public TickSoundPlayer tickSoundPlayer;
    public AxisRotator axisRotator;

   void Start()
{
    try
    {
        serialPort = new SerialPort("COM5", 9600);
        serialPort.Open();
        serialPort.ReadTimeout = 10;
        Debug.Log("Serial Connected");
    }
    catch (System.Exception e)
    {
        Debug.Log("Serial error: " + e.Message);
    }
}

    void Update()
    {
        if (serialPort != null && serialPort.IsOpen)
        {
            try
            {
                string data = serialPort.ReadLine();
                if(string.IsNullOrEmpty(data)) return;
                int value = int.Parse(data);
                axisRotator.Rotate(value);
                transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime * value * -1f);
                tickSoundPlayer.PlayTick();
            }
            catch { }
        }
    }

    void OnApplicationQuit()
    {
        if (serialPort != null && serialPort.IsOpen)
        {
            serialPort.Close();
        }
    }
}
