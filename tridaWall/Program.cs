

Wall wall = new Wall(2, 5, "Suchanovnik");

wall.PrintInfo();




class Wall
{
     public float height;
     public float width; 
     public string material;

     public Wall(float height, float width, string material)
     {
          this.height = height;
          this.width = width;
          this.material = material;
     }

     public float GetSurface()
     {
          float vysldek = height * width;
          return vysldek;
     }

     public void PrintInfo()
     {
          Console.WriteLine(" Výška:::: " + height + " Tlustnost " + width + " Plocha zdi je::::: " + GetSurface() + "(brambor) materál:::: " + material);
     }
}