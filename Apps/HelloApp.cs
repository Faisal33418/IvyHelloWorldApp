namespace IvyHelloWorldApp.Apps;

[App(icon: Icons.PartyPopper, title: "Hello Ivy")]
public class HelloApp : ViewBase
{
    public override object? Build()
    {
        return Layout.Center()
               | (new Card(
                   Layout.Vertical().Gap(6).Padding(2)
                   | Text.H1("Hello, Ivy Framework! ")
                   | Text.Block("This is my first Ivy app.")
                   | new Separator()
                   | Text.Markdown("⭐ Check out the [Ivy Framework on GitHub](https://github.com/Ivy-Interactive/Ivy-Framework)")
                 )
                 .Width(Size.Units(120).Max(500)));
    }
}
