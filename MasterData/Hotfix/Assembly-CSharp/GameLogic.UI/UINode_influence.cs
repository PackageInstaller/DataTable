using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_influence : MonoBehaviour
{
	public UIWidget uiWidget_content;

	public Animation uiAnim_content;

	public UI2DSprite uiSprite_logo;

	public UILabel uiLabel_name;

	private GameData_CatalogInfluence _data;

	public int Index { get; private set; }

	public void OnDestroy()
	{
		_data = null;
		Index = 0;
	}

	public void CB_Click()
	{
		if (_data != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_CatalogInfluence_OpenDetail>()?.Invoke(_data);
		}
	}

	public void RefreshData(GameData_CatalogInfluence influenceData, int index)
	{
		if (influenceData != null)
		{
			_data = influenceData;
			Index = index;
			uiSprite_logo.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CatalogInfluence.GetSprite(influenceData.logo);
			uiLabel_name.text = influenceData.name;
		}
	}

	public void PlayShow()
	{
		uiAnim_content.Play();
	}

	public void PlayHide()
	{
		uiWidget_content.alpha = 0f;
	}
}
