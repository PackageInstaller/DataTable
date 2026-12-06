using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.MessageModule;

public struct CompTeammateData : IDynamicData
{
	public Buddy buddy;

	public bool isLeader;

	public string portrait;

	public TeammateState state;

	public int power;

	public static CompTeammateData Default => new CompTeammateData(null, isLeader: false, TeammateState.Common);

	public CompTeammateData(Buddy buddy, bool isLeader, TeammateState state)
	{
		this.buddy = buddy;
		if (buddy != null && buddy.BindChar != null)
		{
			power = buddy.BindChar.GetCombatPower();
			if (buddy != null)
			{
				if (buddy.BindChar?.Data != null)
				{
					portrait = buddy.BindChar.Data.icon;
				}
				else
				{
					portrait = DataMisc.GetDefaultLiPortrait(buddy.BindChar.Data.ID);
				}
			}
			else
			{
				portrait = string.Empty;
			}
		}
		else
		{
			this.buddy = null;
			power = 0;
			portrait = string.Empty;
		}
		this.isLeader = isLeader;
		this.state = state;
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.Teammate;
	}

	public bool Equals(CompTeammateData other)
	{
		if (Valid() && other.Valid())
		{
			return buddy.ID == other.buddy.ID;
		}
		return false;
	}

	public bool Valid()
	{
		return buddy != null;
	}

	public void Dispose()
	{
		buddy = null;
	}
}
