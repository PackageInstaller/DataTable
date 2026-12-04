using CSnap.Gameplay;
using CSnap.UIFramework;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class GetPropRewardItem : AUIItemView
{
	private enum LanguageEnum
	{
		FirstGet = 166701,
		Got
	}

	private string[] _qualityColor = new string[6]
	{
		string.Empty,
		"dadbe2",
		"abcb42",
		"25bafb",
		"b786ff",
		"ff8400"
	};

	private MonoGetPropRewardItem _monoItem;

	private new Animation _anim;

	protected override void OnInit()
	{
		base.OnInit();
		if (_monoItem == null)
		{
			_monoItem = GetComponent<MonoGetPropRewardItem>();
		}
		if (_anim == null)
		{
			_anim = GetComponent<Animation>();
		}
	}

	public void RefreshItemInfo(uint iItemId, long lNum, bool bIsFirst)
	{
		PlayAnim(isOutAnim: false);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)iItemId);
		if (itemsBase != null)
		{
			_monoItem.txtTitle.SetTBText(bIsFirst ? 166701 : 166702);
			_monoItem.txtDesc.SetTBText(itemsBase.Name);
			_monoItem.txtNum.SetText("<size=22>x</size>" + LongToStringCache.ToStringCached(lNum));
			ComItem component = _monoItem.transComItem.GetComponent<ComItem>();
			if (component != null)
			{
				component.ShowItemView((int)iItemId, 0L);
				component.SetNum(0L, forceHide: true);
			}
			UIUtils.SetRawImageColor(_monoItem.rawimgQuality, _qualityColor[itemsBase.Quality]);
		}
	}

	public void PlayAnim(bool isOutAnim = true)
	{
		if (_anim == null)
		{
			_anim = GetComponent<Animation>();
		}
		if (!isOutAnim)
		{
			_anim.PlayQueued("Ani_GetPropRewardItem_In");
		}
		else
		{
			_anim.PlayQueued("Ani_GetPropRewardItem_Out");
		}
	}
}
