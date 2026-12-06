using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RankItemCtrl : HotBehaviour
{
	public Image RankImage;

	public Text RankText;

	public GameObject NoRank;

	public GameObject Tip;

	public RawImage PlayerIcon;

	public Text Name;

	public Text Score;

	public Transform[] Pos;

	private RankData _data;

	private List<SupportCardItemCtrl> _listCard = new List<SupportCardItemCtrl>();

	public static RankItemCtrl Show(Transform parentTran)
	{
		return LogicUtils.AddGameObjectChild(parentTran, "ScenePrefabs/BossChallenge/RankItem", -1, string.Empty).GetHotComponent<RankItemCtrl>();
	}

	public void Init(RankData data, bool isPlayer)
	{
		_data = data;
		if (_data.RankNumber >= 1 && _data.RankNumber <= 3)
		{
			WMResourcesHelper.LoadSpriteToImage(RankImage, "BossChallenge", "ui-zy-phb-" + _data.RankNumber);
			RankText.gameObject.SetActive(value: false);
			NoRank.SetActive(value: false);
			Name.text = _data.NickName;
		}
		else if (_data.RankNumber >= 1 && _data.RankNumber <= 50)
		{
			RankImage.gameObject.SetActive(value: false);
			RankText.gameObject.SetActive(value: true);
			RankText.text = _data.RankNumber.ToString();
			NoRank.SetActive(value: false);
			Name.text = _data.NickName;
		}
		else
		{
			RankImage.gameObject.SetActive(value: false);
			RankText.gameObject.SetActive(value: false);
			NoRank.SetActive(value: true);
			Name.text = "<color=#1a1b1b>" + _data.NickName + "</color>";
		}
		Tip.SetActive(isPlayer);
		WMResourcesHelper.LoadTextureToRawImage(PlayerIcon, HomePageCtrl.GetHeadImgPath(_data.PlayerHeadId, _data.PlayerHeadSkinId, _data.Sex), (Texture tex) =>
		{
			PlayerIcon.SetNativeSize();
		});
		Score.text = _data.BossScore.ToString();
		for (int num = 0; num < Pos.Length; num++)
		{
			if (_listCard.Count <= num)
			{
				SupportCardItemCtrl item = SupportCardItemCtrl.GetItem(Pos[num]);
				_listCard.Add(item);
				item.gameObject.SetActive(value: false);
			}
			else
			{
				_listCard.get_Item(num).gameObject.SetActive(value: false);
			}
		}
		for (int num2 = 0; num2 < _data.CardList.Count; num2++)
		{
			CardBaseModel cardBaseModel = _data.CardList.get_Item(num2);
			_listCard.get_Item(num2).gameObject.SetActive(value: true);
			_listCard.get_Item(num2).Show(cardBaseModel.CardId, cardBaseModel.SkinId, cardBaseModel.Level, cardBaseModel.Elite, cardBaseModel.Stars, cardBaseModel.ArmySoldier);
		}
	}
}
