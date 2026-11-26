using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeDormData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "hero_pajamas")]
	public List<DormHeroPajamas> heroPajamas { get; } = new List<DormHeroPajamas>();

	[ProtoMember(2, Name = "back_ground_scene")]
	public Rewards backGroundScene { get; set; }

	[ProtoMember(3, Name = "hero_back_ground")]
	public List<DormHeroBackGround> heroBackGrounds { get; } = new List<DormHeroBackGround>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (DormHeroPajamas heroPajama in heroPajamas)
		{
			if (heroPajama != null)
			{
				ProtoFactory.Recycle(heroPajama);
			}
		}
		heroPajamas.Clear();
		if (backGroundScene != null)
		{
			ProtoFactory.Recycle(backGroundScene);
			backGroundScene = null;
		}
		foreach (DormHeroBackGround heroBackGround in heroBackGrounds)
		{
			if (heroBackGround != null)
			{
				ProtoFactory.Recycle(heroBackGround);
			}
		}
		heroBackGrounds.Clear();
	}
}
