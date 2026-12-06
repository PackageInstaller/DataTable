using System.Collections.Generic;
using IWanna;
using UnityEngine;

public class LADFANGBAMJ : HACCLGLOGIK
{
	private readonly Collider2D[] FIBIPKMKMEJ = new Collider2D[16];

	private readonly HashSet<IWannaActorBase> FCCLKAPJDNH = new HashSet<IWannaActorBase>();

	public void DGFCIHCNDKP(LLANCDDAKGA JDNMKPCKAOB, Actor HLENOEFFOKD)
	{
		IWannaPlayerBlackboard wannaPlayerBlackboard = HLENOEFFOKD.LIDAOPJEMCN<IWannaPlayerBlackboard>();
		if (wannaPlayerBlackboard == null || wannaPlayerBlackboard.Ability == null)
		{
			return;
		}
		wannaPlayerBlackboard.AnimationProxy.PADJHECFOCO(PlayerAnimationStatus.Attack);
		wannaPlayerBlackboard.SwordEffect?.PADJHECFOCO();
		IWannaGameAbilityAttributeSet attributes = wannaPlayerBlackboard.Ability.Attributes;
		int num = (int)attributes.GMBACJEEACH(IWannaGameAbilityAttributeType.Damage);
		float num2 = attributes.GMBACJEEACH(IWannaGameAbilityAttributeType.HitboxCenterX);
		float y = attributes.GMBACJEEACH(IWannaGameAbilityAttributeType.HitboxCenterY);
		float num3 = attributes.GMBACJEEACH(IWannaGameAbilityAttributeType.HitboxSizeX);
		float num4 = attributes.GMBACJEEACH(IWannaGameAbilityAttributeType.HitboxSizeY);
		if (num3 <= 0f || num4 <= 0f)
		{
			return;
		}
		float num5 = ((wannaPlayerBlackboard.SpineRoot != null && wannaPlayerBlackboard.SpineRoot.localScale.x < 0f) ? (-1f) : 1f);
		Vector2 point = (Vector2)HLENOEFFOKD.transform.position + new Vector2(num5 * num2, y);
		FCCLKAPJDNH.Clear();
		int num6 = Physics2D.OverlapBoxNonAlloc(point, new Vector2(num3, num4), 0f, FIBIPKMKMEJ, -1);
		IWannaActorBase pGLIFEADPLM = HLENOEFFOKD as IWannaActorBase;
		for (int i = 0; i < num6; i++)
		{
			Collider2D collider2D = FIBIPKMKMEJ[i];
			if (!(collider2D == null))
			{
				IWannaActorBase wannaActorBase = IWannaActorBase.GMBACJEEACH(collider2D.gameObject);
				if (!(wannaActorBase == null) && !wannaActorBase.AFGJDJJPBKG() && !(wannaActorBase.CCJOJNIGGBE == null) && wannaActorBase.CCJOJNIGGBE.damageable && !wannaActorBase.CCJOJNIGGBE.HGBHMBPHKEE(HAFEAFKOIAH.DisableControlTag) && (wannaActorBase.CCJOJNIGGBE.BulletEffect & HEHCLOLJJPI.FromPlayer) != 0 && FCCLKAPJDNH.Add(wannaActorBase))
				{
					HDCKEOJNJHH hDCKEOJNJHH = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<HDCKEOJNJHH>();
					hDCKEOJNJHH.LOKMLJIFKIO = -num;
					hDCKEOJNJHH.PGLIFEADPLM = pGLIFEADPLM;
					wannaActorBase.MLPLHOKHBLE(hDCKEOJNJHH);
				}
			}
		}
		FCCLKAPJDNH.Clear();
	}
}
