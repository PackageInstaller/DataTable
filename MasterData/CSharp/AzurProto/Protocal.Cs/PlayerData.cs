using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "basic_info")]
	public PlayerBasicInfo basicInfo { get; set; }

	[ProtoMember(3, Name = "heros_info")]
	public PlayerHerosInfo herosInfo { get; set; }

	[ProtoMember(5, Name = "sbag_infos")]
	public BagInfo sbagInfos { get; set; }

	[ProtoMember(6, Name = "attr_infos")]
	public PlayerAttrInfo attrInfos { get; set; }

	[ProtoMember(8, Name = "soulessence_infos")]
	public SoulEssenceBagInfo soulessenceInfos { get; set; }

	[ProtoMember(20, Name = "group_mgrs")]
	public List<GroupManager> groupMgrs { get; } = new List<GroupManager>();

	[ProtoMember(27, Name = "guide_infos")]
	public GuideInfo guideInfos { get; set; }

	[ProtoMember(29, Name = "settings")]
	public GameClientSetting settings { get; set; }

	[ProtoMember(30, Name = "home_settings")]
	public GameClientSetting homeSettings { get; set; }

	[ProtoMember(31, Name = "catch_world_boss_info")]
	public PlayerCatchWorldBossInfo catchWorldBossInfo { get; set; }

	[ProtoMember(32, Name = "custom_options")]
	public ClientCustomOptions customOptions { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (basicInfo != null)
		{
			ProtoFactory.Recycle(basicInfo);
			basicInfo = null;
		}
		if (herosInfo != null)
		{
			ProtoFactory.Recycle(herosInfo);
			herosInfo = null;
		}
		if (sbagInfos != null)
		{
			ProtoFactory.Recycle(sbagInfos);
			sbagInfos = null;
		}
		if (attrInfos != null)
		{
			ProtoFactory.Recycle(attrInfos);
			attrInfos = null;
		}
		if (soulessenceInfos != null)
		{
			ProtoFactory.Recycle(soulessenceInfos);
			soulessenceInfos = null;
		}
		foreach (GroupManager groupMgr in groupMgrs)
		{
			if (groupMgr != null)
			{
				ProtoFactory.Recycle(groupMgr);
			}
		}
		groupMgrs.Clear();
		if (guideInfos != null)
		{
			ProtoFactory.Recycle(guideInfos);
			guideInfos = null;
		}
		if (settings != null)
		{
			ProtoFactory.Recycle(settings);
			settings = null;
		}
		if (homeSettings != null)
		{
			ProtoFactory.Recycle(homeSettings);
			homeSettings = null;
		}
		if (catchWorldBossInfo != null)
		{
			ProtoFactory.Recycle(catchWorldBossInfo);
			catchWorldBossInfo = null;
		}
		if (customOptions != null)
		{
			ProtoFactory.Recycle(customOptions);
			customOptions = null;
		}
	}
}
