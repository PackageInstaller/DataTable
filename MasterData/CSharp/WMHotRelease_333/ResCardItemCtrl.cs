using UnityEngine;
using UnityEngine.UI;

public class ResCardItemCtrl : HotBehaviour
{
	public RawImage HeadIcon;

	public GameObject New;

	public Image Team;

	public GameObject[] Stars;

	public Transform BG;

	public RawImage BottomLine;

	private GameObject _bottom;

	private GameObject _top;

	private int _start;

	public static ResCardItemCtrl GetItem(GameObject parent, int cardId, bool isNew)
	{
		ResCardItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/UICommon/ResCardItem", -1, string.Empty).GetHotComponent<ResCardItemCtrl>();
		hotComponent.Init(cardId, isNew);
		return hotComponent;
	}

	private void Init(int cardId, bool isNew)
	{
		CardBaseModel cardBaseModel = new CardBaseModel();
		cardBaseModel = cardBaseModel.InitStaticModel(cardId, 0, 1);
		WMResourcesHelper.LoadTextureToRawImage(HeadIcon, "Textures/CardGetFace/" + cardBaseModel.SkinInfo.PaintingGetFace + ".png", (Texture tex) =>
		{
			HeadIcon.SetNativeSize();
		});
		WMResourcesHelper.LoadSpriteToImage(Team, "SoldierType", "soldier_type_v5_" + (int)cardBaseModel.ArmySoldier);
		Team.SetNativeSize();
		WMResourcesHelper.LoadTextureToRawImage(BottomLine, "Textures/CommonResGet/bk-gb-" + cardBaseModel.Stars + ".png");
		for (int num = 0; num < cardBaseModel.Stars; num++)
		{
			Stars[num].SetActive(value: true);
		}
		_start = cardBaseModel.Stars;
		if (cardBaseModel.Stars >= 2)
		{
			_bottom = LogicUtils.AddGameObjectChild(BG, "Effect/UIEffect/BaoKa/chuhuo01_" + cardBaseModel.Stars, -1, string.Empty);
			_top = LogicUtils.AddGameObjectChild(BG.parent.transform, "Effect/UIEffect/BaoKa/chuhuo02_" + cardBaseModel.Stars, -1, string.Empty);
			_top.transform.localPosition = new Vector2(0f, 0f);
			_bottom.transform.localPosition = new Vector2(0f, 0f);
			New.transform.SetAsLastSibling();
		}
		RedPoint.ShowNew(New.transform);
		New.SetActive(isNew);
	}

	public int ReturnStarts()
	{
		return _start;
	}

	public void StartRaw()
	{
		if (_bottom != null)
		{
			_bottom.SetActive(value: true);
		}
		if (_top != null)
		{
			_top.SetActive(value: true);
		}
	}
}
