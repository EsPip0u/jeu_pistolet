using UnityEngine;

public class cameraEffect : MonoBehaviour{
    private PlayerControl controls;
    void Awake()
    {
        controls = new PlayerControl();
    }
    void OnEnable()
    {
        controls.Enable();
    }

    void OnDisable()
    {
        controls.Disable();
    }
    void Update()
    {
        if (controls.player.run.ReadValue<float>() > 0)
        {
            Camera.main.fieldOfView = Mathf.Lerp(Camera.main.fieldOfView, 80f, Time.deltaTime * 5f);
        }
        else
        {
            Camera.main.fieldOfView = Mathf.Lerp(Camera.main.fieldOfView, 60f, Time.deltaTime * 5f);
        }
    }
}
