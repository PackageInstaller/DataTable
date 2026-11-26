using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelStat : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(4, Name = "play_skill_record")]
	public List<KiboDuelPlayerSkillCastRecord> playSkillRecords { get; } = new List<KiboDuelPlayerSkillCastRecord>();

	[ProtoMember(5, Name = "cost_change_record")]
	public List<KiboDuelCostChangeRecord> costChangeRecords { get; } = new List<KiboDuelCostChangeRecord>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (KiboDuelPlayerSkillCastRecord playSkillRecord in playSkillRecords)
		{
			if (playSkillRecord != null)
			{
				ProtoFactory.Recycle(playSkillRecord);
			}
		}
		playSkillRecords.Clear();
		foreach (KiboDuelCostChangeRecord costChangeRecord in costChangeRecords)
		{
			if (costChangeRecord != null)
			{
				ProtoFactory.Recycle(costChangeRecord);
			}
		}
		costChangeRecords.Clear();
	}
}
