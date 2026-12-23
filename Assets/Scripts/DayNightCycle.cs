using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.UIElements;

public class DayNightCycle : MonoBehaviour
{

    public Light light;
    public float rotationSpeed;

    public Material skybox;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        skybox = RenderSettings.skybox;
        skybox.SetFloat("_Exposure", 1.77f);
    }

    // Changes the sky from daytime -> nighttime
    void Update()
    {
        light.transform.Rotate(Vector3.right, rotationSpeed * Time.deltaTime);

        float angleOfSun = Mathf.DeltaAngle(0f, light.transform.eulerAngles.x);

        if (angleOfSun <= -11f)
        {
            rotationSpeed = 0;
        }

        float currentExposure = skybox.GetFloat("_Exposure");

        float newExposure = Mathf.MoveTowards(currentExposure, 0f, 0.20f * Time.deltaTime);

        skybox.SetFloat("_Exposure", newExposure);
    }
}
