using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UINode_AwakenNode : MonoBehaviour
{
	public UI2DSprite sprite_icon;

	public UILabel label_level;

	public Transform trans_content;

	public GameObject uiObj_effect;

	private GameData_CharacterAwaken _characterAwaken;

	public void CB_Click()
	{
		if (_characterAwaken != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_UIPop_CharacterAwaken_SelectAwakenNode>()?.Invoke(_characterAwaken);
		}
	}

	private void Update()
	{
		transform.rotation = Quaternion.identity;
	}

	public void RefreshData(GameData_CharacterAwaken characterAwaken, int index)
	{
		if (characterAwaken == null)
		{
			return;
		}
		_characterAwaken = characterAwaken;
		RefreshActive(active: false);
		RefreshRed(red: false);
		RefreshLevel(index);
		RefreshEffect(showEffect: false);
		if (characterAwaken.stageType == 1)
		{
			GameData_CatalogInfluence catalogInfluenceByCharacterId = DataMisc.GetCatalogInfluenceByCharacterId(characterAwaken.characterID);
			if (catalogInfluenceByCharacterId != null)
			{
				GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().CatalogInfluence.GetSprite(catalogInfluenceByCharacterId.logo));
			}
		}
		else
		{
			GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(characterAwaken.characterID);
			if (data != null)
			{
				GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().AwakenNode.GetSprite(data.icon));
			}
		}
	}

	private void RefreshLevel(int level)
	{
		GLMisc.SetText(label_level, level.ToString());
	}

	public void RefreshActive(bool active)
	{
		if (active)
		{
			GLMisc.SetSpriteGray(sprite_icon, in_gray: false);
		}
		else
		{
			GLMisc.SetSpriteGray(sprite_icon, in_gray: true);
		}
	}

	public void RefreshRed(bool red)
	{
		if (_characterAwaken == null)
		{
			GLMisc.SetRedPoint(trans_content, active: false);
		}
		else if (_characterAwaken.stageType == 1)
		{
			GLMisc.SetRedPoint(trans_content, red, 90, 90);
		}
		else
		{
			GLMisc.SetRedPoint(trans_content, red, 75, 75);
		}
	}

	public void RefreshPosition(Vector3 pos)
	{
		transform.localPosition = pos;
	}

	public void RefreshEffect(bool showEffect)
	{
		GLMisc.SetActive(uiObj_effect, showEffect);
	}

	public void PlayOpenAnim()
	{
		GLMisc.PlayAnimation(transform, "UIPop_CharacterAwaken_AwakenNode_Open");
	}

	public void PlayInteractAnim()
	{
		GLMisc.PlayAnimation(transform, "UIPop_CharacterAwaken_AwakenNode_Interact", 1f, () =>
		{
			RefreshActive(active: true);
		});
	}
}
