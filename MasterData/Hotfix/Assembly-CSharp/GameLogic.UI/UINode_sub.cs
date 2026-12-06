using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_sub : MonoBehaviour
{
	public UI2DSprite uiSprite_logo;

	public UILabel uiLabel_name;

	private GameData_CatalogInfluence _data;

	public void OnDestroy()
	{
		_data = null;
	}

	public void CB_Click()
	{
		if (_data != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_CatalogInfluence_CheckSub>()?.Invoke(_data);
		}
	}

	public void RefreshData(GameData_CatalogInfluence influenceData)
	{
		if (influenceData != null)
		{
			_data = influenceData;
			uiSprite_logo.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CatalogInfluenceSquare.GetSprite(influenceData.logo);
			uiLabel_name.text = influenceData.name;
		}
	}
}
