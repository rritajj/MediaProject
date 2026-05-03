using UnityEngine;

public class ThemeManager : MonoBehaviour
{
    public GameObject chillRoom;
    public GameObject neutralRoom;
    public GameObject partyRoom;

    public Animator animator;
    public AudioSource music;

    public AudioClip chillMusic;
    public AudioClip neutralMusic;
    public AudioClip partyMusic;

    public GameObject themePanel;

    void DisableAllRooms()
    {
        chillRoom.SetActive(false);
        neutralRoom.SetActive(false);
        partyRoom.SetActive(false);
    }

    public void SetChill()
    {
        DisableAllRooms();
        chillRoom.SetActive(true);

        animator.speed = 0.8f;

        music.clip = chillMusic;
        music.Play();

        themePanel.SetActive(false);
    }

    public void SetNeutral()
    {
        DisableAllRooms();
        neutralRoom.SetActive(true);

        animator.speed = 1f;

        music.clip = neutralMusic;
        music.Play();

        themePanel.SetActive(false);
    }

    public void SetParty()
    {
        DisableAllRooms();
        partyRoom.SetActive(true);

        animator.speed = 2f;

        music.clip = partyMusic;
        music.Play();

        themePanel.SetActive(false);
    }
}