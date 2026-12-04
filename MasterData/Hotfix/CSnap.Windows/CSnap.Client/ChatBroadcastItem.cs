#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class ChatBroadcastItem : AUIItemView
{
	private MonoChatBroadcastItem monoData;

	private int _navId;

	protected override void OnInit()
	{
		base.OnInit();
		monoData = GetComponent<MonoChatBroadcastItem>();
		monoData.btnGo.onClick.AddListener(OnClickGo);
	}

	protected override void OnClear()
	{
		base.OnClear();
		monoData.btnGo.onClick.RemoveListener(OnClickGo);
		monoData = null;
	}

	public void RefreshData(UserBaseSimpleShow userData, int itemId, int navId)
	{
		_navId = 0;
		string text = string.Empty;
		string value = string.Empty;
		string text2 = string.Empty;
		string value2 = string.Empty;
		string value3 = string.Empty;
		string text3 = "</link>";
		Tables tables = PbConfigManager.GetTables();
		ItemsBase itemsBase = tables.TbItemsBase.Get(itemId);
		if (userData != null)
		{
			text = ((userData.UserId != ModelFacade4All.GetModel<ModelPlayer>().UserData.userId) ? $"<link=\"user:{userData.UserId}\">{UIUtils.ClientDisplayUserName(userData.UserName)}</link>" : UIUtils.ClientDisplayUserName(userData.UserName));
		}
		if (itemsBase != null)
		{
			Navigate navigate = tables.TbNavigate.Get(navId);
			if (navigate == null)
			{
				navigate = tables.TbNavigate.Get(itemsBase.RewardBroadcast);
			}
			if (navigate != null)
			{
				_navId = navigate.Id;
				LocalizationManager.Instance.TryGetLanguage((ulong)navigate.Name.Value, out value2);
			}
			if (itemsBase.Type == 105)
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out value);
				cfg.common.RoleSkin roleSkin = tables.TbRoleSkin.Get(itemsBase.Param1);
				if (roleSkin != null)
				{
					value3 = $"<link=\"roleskin:{roleSkin.Id}\">";
					text2 = UIUtils.GetQualityColor((EItemQuality)itemsBase.Quality);
				}
			}
			else if (itemsBase.Type == 106)
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out value);
				cfg.common.WeaponSkin weaponSkin = tables.TbWeaponSkin.Get(itemsBase.Param1);
				if (weaponSkin != null)
				{
					value3 = $"<link=\"weaponskin:{weaponSkin.Id}\">";
					text2 = UIUtils.GetQualityColor((EItemQuality)itemsBase.Quality);
				}
			}
			else
			{
				CSnapLogInstance.Error("[Chat][广播]参数有误，itemId[{0}]不是皮肤", itemId.ToString());
				if (LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out value))
				{
					text2 = UIUtils.GetQualityColor((EItemQuality)itemsBase.Quality);
				}
			}
		}
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(value))
		{
			UIUtils.SetActive(gameObject, flag: true);
			LocalizationManager.Instance.TryGetLanguage(12215uL, out var value4);
			if (string.IsNullOrEmpty(value4))
			{
				return;
			}
			if (!string.IsNullOrEmpty(value3))
			{
				int num = value4.IndexOf("<color=#{2}>");
				if (num > 0)
				{
					value4 = value4.Insert(num, value3) + text3;
				}
			}
			monoData.txtDes.SetText(string.Format(value4, text, value2, text2, value));
		}
		else
		{
			CSnapLogInstance.Error("[Chat][广播]参数有误，itemId:{0}", itemId.ToString());
			UIUtils.SetActive(gameObject, flag: false);
		}
	}

	private void OnClickGo()
	{
		NavigateController.Instance.DoActivityNavigateByNavId(_navId);
	}
}
