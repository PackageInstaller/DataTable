namespace Lens.Framework.Utility;

public interface ICustomBattleVerifyInfo
{
	int relatedIndex { get; }

	int skillVerifyType { get; }

	long source_id { get; }

	ulong opTime { get; }

	ulong battleIndex { get; }
}
