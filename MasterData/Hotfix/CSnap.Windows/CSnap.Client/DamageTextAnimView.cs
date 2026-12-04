using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class DamageTextAnimView : AUIItemView
{
	[SerializeField]
	public RectTransform rectTrans;

	[SerializeField]
	public Animation anim;

	[SerializeField]
	public UITextMeshPro text;

	[Header("第二档的单次伤害阈值")]
	public int SecondMinThisDamage = 10;

	[Header("第三档的单次伤害阈值(必须大于第二档)")]
	public int ThirdMinThisDamage = 20;

	public const string Ani_BattleHitCountPanelController_Num_Add = "Ani_BattleHitCountPanelController_Num_Add";

	public const string Ani_BattleHitCountPanelController_Num_Add_2 = "Ani_BattleHitCountPanelController_Num_Add_2";

	public void PlayAnim(string animName)
	{
		anim?.Play(animName);
	}

	public void SetDamageType(FCreateDamageTextInfo info)
	{
		int damageNum = info.DamageNum;
		text.text = "+" + damageNum;
		if (damageNum >= ThirdMinThisDamage)
		{
			PlayAnim("Ani_BattleHitCountPanelController_Num_Add_2");
		}
		else if (damageNum >= SecondMinThisDamage)
		{
			PlayAnim("Ani_BattleHitCountPanelController_Num_Add");
		}
	}

	public void SetByDamage(long thisDamage)
	{
		text.text = "+" + thisDamage;
		if (thisDamage > ThirdMinThisDamage)
		{
			PlayAnim("Ani_BattleHitCountPanelController_Num_Add2");
		}
		if (thisDamage > SecondMinThisDamage)
		{
			PlayAnim("Ani_BattleHitCountPanelController_Num_Add");
		}
	}

	public void OnRelease()
	{
		gameObject.SetActive(value: false);
		rectTrans.localPosition = Vector3.zero;
		rectTrans.localRotation = Quaternion.identity;
		rectTrans.localScale = Vector3.one;
		anim?.Stop();
		text.text = string.Empty;
		text.rectTransform.localRotation = Quaternion.identity;
		text.rectTransform.localScale = Vector3.one;
	}
}
