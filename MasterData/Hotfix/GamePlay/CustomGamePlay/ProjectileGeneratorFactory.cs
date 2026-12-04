namespace CustomGamePlay;

public class ProjectileGeneratorFactory
{
	public static IProjectileGenerator CreateAttackController(ProjectileGeneratorType generatorType)
	{
		return generatorType switch
		{
			ProjectileGeneratorType.GeneratorBase => (IProjectileGenerator)new ProjectileGenerator_Base(), 
			ProjectileGeneratorType.GeneratorSector => new ProjectileGenerator_Sector(), 
			_ => null, 
		};
	}
}
