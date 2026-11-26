using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellBattleEnergy : UIModule
{
	protected class Const
	{
		public static string go_cd = "go_cd";

		public static string fillAmount = "fillAmount";

		public static string go_node = "go_node";

		public static string go_high = "go_high";
	}

	public int index = -1;

	private Animation _anim;

	public override void Created()
	{
		_anim = bind.GetComponent<Animation>("anim");
	}

	public void SetNodeActive(bool active)
	{
		bind.SetBool(Const.go_node, active);
	}

	public void SetCDNodeActive(bool active)
	{
		bind.SetBool(Const.go_cd, active);
	}

	public void SetHighNodeActive(bool active)
	{
		bind.SetBool(Const.go_high, active);
	}

	public void SetCDFillCount(float count)
	{
		bind.SetFloat(Const.fillAmount, count);
	}

	public void ResetNodeScale()
	{
		bind.GetComponent<RectTransform>("rectNode").localScale = Vector3.one;
	}

	public void ResetCdNodeScale()
	{
		bind.GetComponent<RectTransform>("rectCdNode").localScale = Vector3.one;
	}

	public void StopAnim()
	{
		_anim.Stop();
	}

	public void PlayAnim(string animName)
	{
		_anim.Play(animName);
	}
}
