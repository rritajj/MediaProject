using UnityEngine;

public class Controller : MonoBehaviour
{
    public AudioSource music;
    public Light roomLight;
    public Transform fan;

    float fanSpeed;
    float lastSliderTime = 0f;
    float autoDelay = 2f;
    public Animator fanAnimator;

    Color[] colors = new Color[]
    {
        Color.red,
        Color.blue,
        new Color(0.5f, 0f, 1f),   // purple
        Color.green,
        Color.yellow,
        new Color(0.8f, 0.3f, 0f)  // dark orange
    };

    // 🎵 تشغيل / إيقاف الموسيقى
    public void ToggleMusic()
    {
        if (music.isPlaying)
            music.Stop();
        else
            music.Play();
    }

    // 🎨 Slider الألوان + الإضاءة
    public void ChangeColor(float value)
    {
        lastSliderTime = Time.time;

        // intensity
        roomLight.intensity = Mathf.Lerp(1f, 5f, value);

        // color
        float t = value * (colors.Length - 1);

        int index = Mathf.FloorToInt(t);
        int next = Mathf.Clamp(index + 1, 0, colors.Length - 1);

        float blend = t - index;

        roomLight.color = Color.Lerp(colors[index], colors[next], blend);
    }

    // 🎵 Slider الصوت
    public void ChangeVolume(float value)
    {
        music.volume = value;
    }

    // 🌀 Slider سرعة الفان
 public void ChangeFanSpeed(float value)
{
    fanAnimator.speed = value * 1.5f;
}

    void Update()
    {
        // 🌀 حركة الفان
        fan.Rotate(0, fanSpeed * Time.deltaTime, 0);

        // 🔁 Auto lighting لو المستخدم ساب السلايدر
        if (Time.time - lastSliderTime > autoDelay)
        {
            AutoClubLight();
        }
    }

    void AutoClubLight()
    {
        float speed = 3.5f;

        float t = Mathf.PingPong(Time.time * speed, 1);

        float index = t * (colors.Length - 1);
        int i = Mathf.FloorToInt(index);
        int next = Mathf.Clamp(i + 1, 0, colors.Length - 1);

        float blend = index - i;

        roomLight.color = Color.Lerp(colors[i], colors[next], blend);

        // flashing مع الموسيقى
        if (music.isPlaying)
        {
            roomLight.intensity = 2 + Mathf.Abs(Mathf.Sin(Time.time * 10)) * 3;
        }
    }
}