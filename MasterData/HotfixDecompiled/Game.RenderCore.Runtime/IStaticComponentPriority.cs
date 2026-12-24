public interface IStaticComponentPriority
{
	int Priority { get; }

	int InstanceId { get; }

	bool activeInHierarchy { get; }
}
