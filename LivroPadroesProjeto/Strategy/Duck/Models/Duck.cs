namespace LivroPadroesProjeto;

public class Duck
{
   public string Name { get; set; }  = string.Empty;
   public IFlyBehavior flyBehavior;

   public void PerformFly()
   {
      flyBehavior.Fly();
   }
}