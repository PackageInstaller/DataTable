using UnityEngine;
using UnityEngine.UI;

public class BattleUISelectBlockUnitInfoCtrl : HotBehaviour
{
	public Text textName;

	public Text HpValue;

	public Text Desc;

	public RawImage Face;

	public Animator LeftAnimator;

	public Transform Panel;

	public Transform Panel2;

	public Text Desc2;

	protected BaseUnitCtrl _unit;

	public static BattleUISelectBlockUnitInfoCtrl GetTip(Transform parent, string path)
	{
		return LogicUtils.AddChild<BattleUISelectBlockUnitInfoCtrl>(parent, path, -1, string.Empty, isSetSizeZero: false);
	}

	protected void Init()
	{
	}

	public void ShowInfo(BlockUnitCtrl unit)
	{
		BlockSelectBoxCtrl.inst.SelectBlock(unit);
		string id = unit.model.cardId.ToString();
		BattleEdit_ElementData byId = MapGridElementsData.inst.GetById(id);
		textName.text = byId.GetName();
		ShowHead(unit.blockModel);
		bool flag = (int)unit.model.Hp != 0;
		ShowPanelWithHp(flag);
		if (flag)
		{
			if (WMClientLanguage.CurrentLanguage == Language.en)
			{
				Desc.resizeTextForBestFit = true;
			}
			Desc.text = byId.GetDesc();
			HpValue.text = string.Concat(new object[4]
			{
				"<color=#D24D51>",
				unit.model.Hp,
				"</color>/",
				unit.model.MaxHp
			});
		}
		else
		{
			if (WMClientLanguage.CurrentLanguage == Language.en)
			{
				Desc2.resizeTextForBestFit = true;
			}
			Desc2.text = byId.GetDesc();
		}
	}

	private void ShowPanelWithHp(bool withHp)
	{
		Panel.localScale = ((!withHp) ? Vector3.zero : Vector3.one);
		Panel2.localScale = ((!withHp) ? Vector3.one : Vector3.zero);
	}

	private void ShowHead(BlockUnitModel model)
	{
		string path = model.blockOriginHeadImg;
		for (int i = 0; i < model.brokenDatas.Count; i++)
		{
			if (model.brokenDatas.get_Item(i).CheckHp(model.Hp) && !string.IsNullOrEmpty(model.brokenDatas.get_Item(i).headPath))
			{
				path = model.brokenDatas.get_Item(i).headPath;
				break;
			}
		}
		WMResourcesHelper.LoadTextureToRawImage(Face, path, (Texture tex) =>
		{
			Face.SetNativeSize();
		});
	}

	protected virtual void ShowAfterCardInfo()
	{
		LeftAnimator.Play("movein");
	}

	public void OnHide()
	{
		BlockSelectBoxCtrl.inst.CancelSelect();
		_unit = null;
	}

	public virtual void BeforeDestroy()
	{
		OnHide();
	}
}
