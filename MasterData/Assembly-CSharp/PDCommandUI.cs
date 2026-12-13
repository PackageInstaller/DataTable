using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PDCommandUI : MonoBehaviour
{
	public GridLayoutGroup Grid;

	public GameObject CommandBtnPrefab;

	public GameObject CommandInputPrefab;

	private string stringToEdit;

	private Dictionary<string, UnityAction> btnDataModelDic = new Dictionary<string, UnityAction>();

	private InputField inputCallVebViewAction;

	private InputField inputCallVebViewCustom;

	private InputField inputUserid;

	private InputField inputRoleid;

	private InputField inputServerid;

	private void Awake()
	{
	}

	private void Start()
	{
		ConfigData();
		foreach (KeyValuePair<string, UnityAction> item in btnDataModelDic)
		{
			if (item.Key.Equals("input_callWebView_action"))
			{
				ConstructCommandInput("输入 action", out inputCallVebViewAction);
			}
			else if (item.Key.Equals("input_callWebView_custom"))
			{
				ConstructCommandInput("输入 custom", out inputCallVebViewCustom);
			}
			else if (item.Key.Equals("input_startgame_userid"))
			{
				ConstructCommandInput("输入 userid", out inputUserid);
			}
			else if (item.Key.Equals("input_startgame_roleid"))
			{
				ConstructCommandInput("输入 roleid", out inputRoleid);
			}
			else if (item.Key.Equals("input_startgame_serverid"))
			{
				ConstructCommandInput("输入 serverid", out inputServerid);
			}
			else
			{
				ConstructCommandBtn(item.Key, item.Value);
			}
		}
	}

	private void ConfigData()
	{
		if (btnDataModelDic == null)
		{
			return;
		}
		btnDataModelDic.Add("init", () =>
		{
			stringToEdit += "init\n";
			PDSDK.Instance.Init();
		});
		btnDataModelDic.Add("login", () =>
		{
			stringToEdit += "start login \n";
			PDSDK.Instance.Login("loginpara");
		});
		btnDataModelDic.Add("input_startgame_userid", null);
		btnDataModelDic.Add("input_startgame_roleid", null);
		btnDataModelDic.Add("input_startgame_serverid", null);
		btnDataModelDic.Add("start game", () =>
		{
			PDSDK.Instance.StartGame("{\"RoleId\":\"" + inputRoleid.text + "\", \"GameUid\":\"" + inputUserid.text + "\", \"RoleLevel\":\"10\", \"ServerId\":\"" + inputServerid.text + "\", \"ServerName\":\"服务器名\", \"GameName\":\"橘色名\", \"Balance\":100, \"PartyName\":\"工会名\",\"VipLevel\":0, \"PushInfo\":\"PushInfo\"}");
		});
		btnDataModelDic.Add("get porducts list", () =>
		{
			PDSDK.Instance.GetProductsList();
		});
		btnDataModelDic.Add("dopay", () =>
		{
			if (PDSDK.goodlistjson != null)
			{
				int num2 = 0;
				if (num2 < PDSDK.goodlistjson.Count)
				{
					string text = PDSDK.goodlistjson[num2]["goods_id"].ToString();
					PDSDK.goodlistjson[num2]["goods_icon"].ToString();
					int num3 = int.Parse(PDSDK.goodlistjson[num2]["goods_number"].ToString());
					string text2 = PDSDK.goodlistjson[num2]["goods_describe"].ToString();
					double num4 = double.Parse(PDSDK.goodlistjson[num2]["goods_price"].ToString());
					int.Parse(PDSDK.goodlistjson[num2]["type"].ToString());
					string text3 = PDSDK.goodlistjson[num2]["goods_register_id"].ToString();
					string text4 = PDSDK.goodlistjson[num2]["goods_name"].ToString();
					PDSDK.Instance.DoPay(text4, num3, text, text3, num4, "我是透传", text2);
				}
			}
		});
		btnDataModelDic.Add("getDeviceID", () =>
		{
			stringToEdit = stringToEdit + PDSDK.Instance.GetDeviceID() + "\n";
		});
		btnDataModelDic.Add("用户中心", () =>
		{
			PDSDK.Instance.userCenter();
		});
		btnDataModelDic.Add("print gameevent", () =>
		{
			string text = "{\"serverid\":\"fwl\"}";
			string text2 = "1";
			PDSDK.Instance.printGameEventLog(text2, text);
			stringToEdit = stringToEdit + " printGameEventLog ID is " + text2 + " remark is " + text + "\n";
		});
		btnDataModelDic.Add("enq", () =>
		{
			Debug.Log(" CallWebView  begin");
			PDSDK.Instance.callWebView("title", 1, 0, "enq", "{\"tag\":\"1001\"}");
		});
		btnDataModelDic.Add("客服", () =>
		{
			PDSDK.Instance.callCustomerServiceWeb();
		});
		btnDataModelDic.Add("加密配置", () =>
		{
			PDSDK_PC.EncryptCommonProperty();
		});
		if (PDSDK.goodlistjson != null)
		{
			for (int num = 0; num < PDSDK.goodlistjson.Count; num++)
			{
				string goodsId = PDSDK.goodlistjson[num]["goods_id"].ToString();
				PDSDK.goodlistjson[num]["goods_icon"].ToString();
				int goodsNumber = int.Parse(PDSDK.goodlistjson[num]["goods_number"].ToString());
				string goodsDescribe = PDSDK.goodlistjson[num]["goods_describe"].ToString();
				double goodsPrice = double.Parse(PDSDK.goodlistjson[num]["goods_price"].ToString());
				int.Parse(PDSDK.goodlistjson[num]["type"].ToString());
				string goodsRegisterId = PDSDK.goodlistjson[num]["goods_register_id"].ToString();
				string goodsName = PDSDK.goodlistjson[num]["goods_name"].ToString();
				btnDataModelDic.Add("商品名称:" + goodsName, () =>
				{
					PDSDK.Instance.DoPay(goodsName, goodsNumber, goodsId, goodsRegisterId, goodsPrice, "我是透传", goodsDescribe);
				});
			}
		}
		btnDataModelDic.Add("input_callWebView_action", null);
		btnDataModelDic.Add("input_callWebView_custom", null);
		btnDataModelDic.Add("callWebView", () =>
		{
			Debug.Log(" callWebView  begin");
			PDSDK.Instance.callWebView("我是标头", 1, 1, inputCallVebViewAction.text, inputCallVebViewCustom.text);
		});
		btnDataModelDic.Add("fb fanpage", () =>
		{
			Debug.Log(" fb fanpage  begin");
			PDSDK.Instance.doOpenFBFanPage();
		});
		btnDataModelDic.Add("getecid", () =>
		{
			Debug.Log("getecid " + PDSDK.Instance.getECID());
		});
	}

	private void ConstructCommandBtn(string _1, UnityAction _1)
	{
		if (!(null == CommandBtnPrefab))
		{
			GameObject gameObject = Object.Instantiate(CommandBtnPrefab);
			gameObject.transform.parent = Grid.transform;
			Button component = gameObject.GetComponent<Button>();
			if ((bool)component)
			{
				component.GetComponentInChildren<Text>().text = _1;
				component.onClick.AddListener(_1);
			}
		}
	}

	private void ConstructCommandInput(string _1, out InputField _1)
	{
		_1 = null;
		if (!(null == CommandInputPrefab))
		{
			GameObject gameObject = Object.Instantiate(CommandInputPrefab);
			gameObject.transform.parent = Grid.transform;
			_1 = gameObject.GetComponent<InputField>();
			_1.text = _1;
		}
	}
}
