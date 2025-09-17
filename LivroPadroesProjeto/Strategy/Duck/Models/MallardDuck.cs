namespace LivroPadroesProjeto;

public class MallardDuck : Duck
{
    public MallardDuck()
    {
        flyBehavior = new NoFly();
    }

    public void SetFlyBehavior(IFlyBehavior fb)
    {
        flyBehavior = fb;
    }
}