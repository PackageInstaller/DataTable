using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoAIFriendData : AliveData
{
	public TDHero config { get; private set; }

	public int nestCoopNpcId { get; private set; }

	public KiBoAICardProperty kiBoAICardProperty { get; private set; }

	public KiBoAIFriendData()
	{
		kiBoAICardProperty = new KiBoAICardProperty();
		propertyList.Add(kiBoAICardProperty);
	}

	public void SetConfig(TDHero tdHero)
	{
		config = tdHero;
	}

	public void SetNestCoopNpcId(int npcId)
	{
		nestCoopNpcId = npcId;
	}

	public override void OnReset()
	{
		config = default;
		nestCoopNpcId = 0;
		base.OnReset();
	}
}
