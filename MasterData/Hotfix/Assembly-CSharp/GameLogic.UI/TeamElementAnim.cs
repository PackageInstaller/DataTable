using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class TeamElementAnim : MonoBehaviour
{
	public UI2DSprite sprite_weak;

	public Animation uiAnim_adapt;

	public GameObject uiObj_active;

	public GameObject[] arrObj_weak = new GameObject[4];

	public GameObject[] arrObj_weakAdd = new GameObject[4];

	public void Refresh(int in_elementType, bool in_fulfill)
	{
		GLMisc.SetActive(sprite_weak.gameObject, in_enable: true);
		GLMisc.SetActive(uiAnim_adapt.gameObject, in_enable: false);
		if (in_fulfill)
		{
			int num = in_elementType - 1;
			for (int i = 0; i < arrObj_weak.Length; i++)
			{
				GLMisc.SetActive(arrObj_weak[i], i == num);
				GLMisc.SetActive(arrObj_weakAdd[i], i == num);
			}
			sprite_weak.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite(UI_Team.ENEMY_ELEMENT + in_elementType);
			sprite_weak.color = CommonColor.GetElementColor(in_elementType);
		}
		else
		{
			sprite_weak.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite(UI_Team.ENEMY_ELEMENT + in_elementType);
			sprite_weak.color = Color.gray;
		}
	}

	public void Active(bool allActive)
	{
		if (allActive)
		{
			GLMisc.SetActive(sprite_weak.gameObject, in_enable: false);
			GLMisc.SetActive(uiAnim_adapt.gameObject, in_enable: true);
			GLMisc.SetActive(uiObj_active, in_enable: true);
			uiAnim_adapt.Rewind();
			uiAnim_adapt.Play();
		}
		else
		{
			GLMisc.SetActive(sprite_weak.gameObject, in_enable: true);
			GLMisc.SetActive(uiAnim_adapt.gameObject, in_enable: false);
			uiAnim_adapt.Stop();
			GLMisc.SetActive(uiObj_active, in_enable: false);
		}
	}
}
