namespace FreezerChamberLibrary.Controls
{
    public class Button
    {
        public string Name { get; }
        public bool IsPressed { get; private set; }

        public Button(string name)
        {
            Name = name;
        }

        public void Press()
        {
            IsPressed = true;
        }

        public void Release()
        {
            IsPressed = false;
        }
    }
}