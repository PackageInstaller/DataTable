namespace Lens.Framework.Avatar;

public interface IAgentProxy
{
	bool Add(IAvatarAgent agent);

	T Get<T>() where T : class, IAvatarAgent;

	bool Remove(IAvatarAgent agent);

	void RemoveAll();
}
