using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[DisallowMultipleComponent]
public abstract class IWannaBlackboardBase : ActorBlackboard
{
	public ActorCollider2D actorCollider;

	public Rigidbody2D actorRigidbody;

	public int baseHP = 1;

	public int curHP;

	public bool damageable;

	public bool destroyOnDie = true;

	public List<IWannaActorTriggerEvent> triggerEvents = new List<IWannaActorTriggerEvent>();

	public bool rebornReset = true;

	public Transform anchorTrans;

	public HEHCLOLJJPI BulletEffect;

	public bool disableInitialize;

	[JDIMOFDFJIA]
	public Vector2 ShotEffectPos;

	public bool JILLNHKEAKG => rebornReset;

	public void PKBJDDMKOOD(HAFEAFKOIAH LCHEENAAGGA)
	{
		if (GONFFBPLNAK.FECPDCGHPEG("ACTOR_STATUS_TAG"))
		{
			HAFEAFKOIAH hAFEAFKOIAH = GONFFBPLNAK.PJJMNKGBKFB<HAFEAFKOIAH>("ACTOR_STATUS_TAG");
			hAFEAFKOIAH |= LCHEENAAGGA;
			GONFFBPLNAK.GADGCNEMIBJ("ACTOR_STATUS_TAG", hAFEAFKOIAH);
		}
	}

	public bool PLMDNFIBIJF(HAFEAFKOIAH LCHEENAAGGA)
	{
		if (!GONFFBPLNAK.FECPDCGHPEG("ACTOR_STATUS_TAG"))
		{
			return false;
		}
		return (GONFFBPLNAK.PJJMNKGBKFB<HAFEAFKOIAH>("ACTOR_STATUS_TAG") & LCHEENAAGGA) == LCHEENAAGGA;
	}

	protected int BGEHJPHGIKO(string AANCOLACKNB)
	{
		return Convert.ToInt32(AANCOLACKNB);
	}

	public virtual void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("baseHP", out value))
		{
			baseHP = Convert.ToInt32(value);
		}
		if (DMLAAAJAFLL.TryGetValue("damageable", out value))
		{
			damageable = Convert.ToInt32(value) == 1;
		}
		if (!KAKPGKPKHFL)
		{
			Reset();
		}
	}

	public bool PEIAMLDAMBO(HEHCLOLJJPI IEELGIJIDAL)
	{
		return (BulletEffect & IEELGIJIDAL) > HEHCLOLJJPI.None;
	}

	public void LENNFMJDCAJ()
	{
		for (int i = 0; i < triggerEvents.Count; i++)
		{
			if (triggerEvents.get_Item(i).actorEvent == BMPBEDMIFDM.OnTriggerEvent)
			{
				CEGJEFDDHMG.IMEHFOJFKKB.LCFMEIBNKCB(triggerEvents.get_Item(i).TriggerId, triggerEvents.get_Item(i).IAHKCEKLMBA);
			}
			if (triggerEvents.get_Item(i).actorEvent == BMPBEDMIFDM.OnPlayerInput)
			{
				LLFGBDBOFJL.IMEHFOJFKKB.BKLNOBHICGJ<BBIJOFNPKHE>("ON_PLAYER_INPUT", triggerEvents.get_Item(i).JBAHFMFMGJE);
			}
			if (triggerEvents.get_Item(i).actorEvent == BMPBEDMIFDM.OnTimerIDEvent)
			{
				CEGJEFDDHMG.IMEHFOJFKKB.NDCBCMJKPEF(triggerEvents.get_Item(i).TimerID, triggerEvents.get_Item(i).IKGLGKIKIBH);
			}
		}
	}

	protected float JEMGOGIHDIO(string AANCOLACKNB)
	{
		return Convert.ToSingle(AANCOLACKNB);
	}

	protected override void CLDCGOOKHAA()
	{
		base.CLDCGOOKHAA();
		GONFFBPLNAK.GADGCNEMIBJ("ACTOR_STATUS_TAG", HAFEAFKOIAH.None);
	}

	protected override void DOOCCEOCFCO()
	{
		base.DOOCCEOCFCO();
	}

	public bool HGBHMBPHKEE(HAFEAFKOIAH LCHEENAAGGA)
	{
		if (!GONFFBPLNAK.FECPDCGHPEG("ACTOR_STATUS_TAG"))
		{
			return false;
		}
		return (GONFFBPLNAK.PJJMNKGBKFB<HAFEAFKOIAH>("ACTOR_STATUS_TAG") & LCHEENAAGGA) > HAFEAFKOIAH.None;
	}

	public void HNEKPLEGCMB(HAFEAFKOIAH LCHEENAAGGA)
	{
		if (GONFFBPLNAK.FECPDCGHPEG("ACTOR_STATUS_TAG"))
		{
			HAFEAFKOIAH hAFEAFKOIAH = GONFFBPLNAK.PJJMNKGBKFB<HAFEAFKOIAH>("ACTOR_STATUS_TAG");
			hAFEAFKOIAH &= ~LCHEENAAGGA;
			GONFFBPLNAK.GADGCNEMIBJ("ACTOR_STATUS_TAG", hAFEAFKOIAH);
		}
	}

	public void PFKGEGHCGAG()
	{
		for (int i = 0; i < triggerEvents.Count; i++)
		{
			if (triggerEvents.get_Item(i).actorEvent == BMPBEDMIFDM.OnTriggerEvent)
			{
				CEGJEFDDHMG.IMEHFOJFKKB.OCCGLOIMNGF(triggerEvents.get_Item(i).TriggerId, triggerEvents.get_Item(i).IAHKCEKLMBA);
			}
			if (triggerEvents.get_Item(i).actorEvent == BMPBEDMIFDM.OnPlayerInput)
			{
				LLFGBDBOFJL.IMEHFOJFKKB.MODICEEOPPK<BBIJOFNPKHE>("ON_PLAYER_INPUT", triggerEvents.get_Item(i).JBAHFMFMGJE);
			}
			if (triggerEvents.get_Item(i).actorEvent == BMPBEDMIFDM.OnTimerIDEvent)
			{
				CEGJEFDDHMG.IMEHFOJFKKB.FHLKNGOMDDH(triggerEvents.get_Item(i).TimerID, triggerEvents.get_Item(i).IKGLGKIKIBH);
			}
		}
	}

	public void GOGOCCHAPGB()
	{
		GONFFBPLNAK.GADGCNEMIBJ("ACTOR_STATUS_TAG", HAFEAFKOIAH.None);
	}

	protected bool CKIFJINKFBM(string AANCOLACKNB)
	{
		return Convert.ToInt32(AANCOLACKNB) == 1;
	}

	public Vector2 BMOPONGKFKO()
	{
		return transform.up;
	}

	public virtual void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		MKBCPAMGEJG.Append($"baseHP:{baseHP},");
		MKBCPAMGEJG.Append($"damageable:{(damageable ? 1 : 0)},");
	}

	public void LLFJKHKAHOJ(BMPBEDMIFDM OFLIDENGHOK)
	{
		for (int i = 0; i < triggerEvents.Count; i++)
		{
			if (triggerEvents.get_Item(i).actorEvent == OFLIDENGHOK)
			{
				triggerEvents.get_Item(i).OONLIDDDICP();
			}
		}
	}

	public virtual void Reset()
	{
		curHP = baseHP;
		GOGOCCHAPGB();
	}
}
