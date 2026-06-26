using System.Media;

namespace cyber_security_awareness_chatbot
{
    public class audio_player
    {
        public void Greeting()
        {
            SoundPlayer player = new SoundPlayer("Assets/Chatbot_greeting.wav");
            player.Play();
        }
    }
}