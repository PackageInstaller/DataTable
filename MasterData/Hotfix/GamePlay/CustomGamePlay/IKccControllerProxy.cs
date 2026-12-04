namespace CustomGamePlay;

public interface IKccControllerProxy
{
	bool IsKccTickable { get; set; }

	void SetKccTickable(bool tickable);
}
