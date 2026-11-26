using Lens.Framework.Utility;
using Protocal.Cs;

public struct CustomBattleVerifyInfo : ICustomBattleVerifyInfo
{
	public ulong battleIndex;

	public ulong relatedIndex;

	public SkillVerifyType skillVerifyType;

	public long source_id;

	public ulong opTime;

	public static CustomBattleVerifyInfo s_null;

	int ICustomBattleVerifyInfo.relatedIndex => (int)relatedIndex;

	int ICustomBattleVerifyInfo.skillVerifyType => (int)skillVerifyType;

	long ICustomBattleVerifyInfo.source_id => source_id;

	ulong ICustomBattleVerifyInfo.opTime => opTime;

	ulong ICustomBattleVerifyInfo.battleIndex => battleIndex;

	public override string ToString()
	{
		return $"battleIndex:{battleIndex} relatedIndex:{relatedIndex} skillVerifyType:{skillVerifyType.ToString()} source_id:{source_id} opTime:{opTime}";
	}
}
