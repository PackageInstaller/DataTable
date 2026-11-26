namespace Lens.Gameplay.Managers.Avatar;

public abstract class TextureProcessBaseCoroutine : WorkerCoroutine
{
	public abstract void Prepare(AvatarData avatarData, GeneratorBase generator);
}
