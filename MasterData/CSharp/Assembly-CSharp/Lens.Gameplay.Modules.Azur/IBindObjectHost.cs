namespace Lens.Gameplay.Modules.Azur;

public interface IBindObjectHost
{
	void Attach(WorldItemBindPoint point);

	void Detach();

	bool IsBinding();
}
