using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GuildChangeNameTask(string _1) : UITask(typeof(GuildChangeNameTask).Name)
{
	private GuildChangeNameUIController m_mainCtrl;

	private LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "GuildUIChangeNameLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionPrefab_ABS/UnionChangeNameUIPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_ctrls = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachPath = "./",
			m_attachLayerName = "GuildUIChangeNameLayer",
			m_ctrlName = "GuildChangeNameUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildChangeNameUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrls;

	public static void StartTask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GuildChangeNameTask).Name);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as GuildChangeNameUIController;
		m_mainCtrl.SetButtonClickListener("m_quitBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_confirmBtn", OnConfirmBtnClick);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isRuning)
		{
			m_mainCtrl.m_stateCtrl.SetToUIStateExtra("Open");
		}
		m_mainCtrl.UpdateView();
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		Pause();
	}

	private void OnConfirmBtnClick(UIControllerBase _1)
	{
		string text = m_mainCtrl.m_nameTxt.text;
		int num = GuildUIUtil.NameCharacterLimit();
		int length = ((text.Length > num) ? num : text.Length);
		text = text.Substring(0, length);
		text = text.Trim();
		m_mainCtrl.m_nameTxt.text = text;
		if (string.IsNullOrEmpty(text))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildSearchGuildNameNull));
		}
		else
		{
			MessageBox.Show(StringTableId.StringTableId_GuideRenameHint, SendChangeNameMsg, null);
		}
	}

	private void SendChangeNameMsg()
	{
		GuildChangeNameNetTask guildChangeNameNetTask = new GuildChangeNameNetTask(m_mainCtrl.m_nameTxt.text);
		guildChangeNameNetTask.EventOnStop += (Task task) =>
		{
			GuildChangeNameNetTask guildChangeNameNetTask2 = task as GuildChangeNameNetTask;
			if (guildChangeNameNetTask2.Result == 0)
			{
				Pause();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildChangeNameNetTask2.Result);
			}
			GuildUITask.RefreshGuildTask();
		};
		guildChangeNameNetTask.Start();
	}
}
