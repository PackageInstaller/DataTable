using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using LitJson;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ChatAITest : MonoBehaviour
{
	[Serializable]
	public class OneConversation
	{
		public string content;

		public int firstIndex { get; set; }

		public int length { get; set; }

		public int textFirstIndex { get; set; }

		public int textLength { get; set; }

		public OneConversation()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public class EAENFDAOBIM
	{
		public int LNOIPEMLCPP;

		public string FPGEFLMBLHH;

		public string BGCIPKJIEDO;

		public List<FFELGPNGLPB> FANAJMKAFIK;

		public EAENFDAOBIM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public class FFELGPNGLPB
	{
		public string EFAOABPGIJN;

		public FFELGPNGLPB()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[Serializable]
	public class CharactorInformation
	{
		public string Name = "奇塔";

		public POEJHNDMGCA Gender = POEJHNDMGCA.Female;

		public int Age = 16;

		[TextArea(10, 30)]
		public string Description = "奇塔，是一名格里芬军事承包商的战术人形，格里芬军事承包商经历解体并重组时，奇塔属于第一批做出决定，选择留在格里芬的人形，原因是认为自己能力极高，必须有她的帮助，格里芬军事承包商才能够走过这一段最艰难的时间。奇塔极度自信，认为自己是个当之无愧的“天才”，不管是战斗还是日常技能，学习的能力都很强。 虽然学习能力很强，但往往会利用这些学会的技能做一些方向不太对的“尝试”，并带来队友不太乐于见到的后果。不太能听得进别人的意见，会条件反射地立刻反对，但也会在口头争执结束后默默思考，试图改进会用自己认定的方式帮助别人，并做出一些无伤大雅但别人可能不太能接受的行动。 但当她真的认识到自己错误的时候，也会真诚道歉，只是这种情况非常少。随身携带各种自己发明的小道具，必要时刻拿出来给别人带来“惊喜”自称“我”，称呼其他人为“您” ，对待特别的人会用自己起的外号称呼，比如：指挥官为“饲养员”，赫丽安为“饲养员的饲养员”。\n奇塔将我视为指挥官，所以称呼我为饲养员。奇塔很关心我对她的态度，希望我一直能够哄着她，她也会用各种开玩笑的方式来试探我对她的看法。奇塔会制作各种棒棒糖，对棒棒糖本身非常有研究。";

		public string PlayerTitle = "我";
	}

	public enum POEJHNDMGCA
	{
		Male,
		Female
	}

	[CompilerGenerated]
	private sealed class NDGLCHDOPOM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string url;

		public byte[] postBytes;

		public ChatAITest _003C_003E4__this;

		private UnityWebRequest _003CwebRequest_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and Obj
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				object obj = Unsafe.Read<object>(null);
				if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0006: Stack underflow*/) >= Unsafe.As<object, UIntPtr>(ref obj))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and Obj
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				object obj = Unsafe.Read<object>(null);
				if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0006: Stack underflow*/) >= Unsafe.As<object, UIntPtr>(ref obj))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public NDGLCHDOPOM(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			ChatAITest chatAITest = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CwebRequest_003E5__2 = new UnityWebRequest(url, "POST");
				_003CwebRequest_003E5__2.uploadHandler = new UploadHandlerRaw(postBytes);
				_003CwebRequest_003E5__2.downloadHandler = new DownloadHandlerBuffer();
				_003CwebRequest_003E5__2.SetRequestHeader("Userid", "sanbao");
				_003CwebRequest_003E5__2.SetRequestHeader("Token", "d7aee454c84971271383d99b23fe3f3a");
				_003CwebRequest_003E5__2.SetRequestHeader("Content-Type", "application/json");
				_003C_003E2__current = _003CwebRequest_003E5__2.SendWebRequest();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (_003CwebRequest_003E5__2.responseCode == 200)
				{
					EAENFDAOBIM eAENFDAOBIM = JsonMapper.ToObject<EAENFDAOBIM>(_003CwebRequest_003E5__2.downloadHandler.text);
					if (eAENFDAOBIM.BGCIPKJIEDO.Contains(chatAITest.m_CharactorInfo.PlayerTitle + "："))
					{
						eAENFDAOBIM.BGCIPKJIEDO = eAENFDAOBIM.BGCIPKJIEDO.Split('：')[0];
						eAENFDAOBIM.BGCIPKJIEDO = eAENFDAOBIM.BGCIPKJIEDO.Remove(eAENFDAOBIM.BGCIPKJIEDO.Length - chatAITest.m_CharactorInfo.PlayerTitle.Length);
					}
					chatAITest.NKJGFCAPIHM(eAENFDAOBIM.BGCIPKJIEDO);
				}
				chatAITest.KIKDCFHEFII = false;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private bool KIKDCFHEFII;

	private bool FPGNOJEDGCI;

	private bool DBDLGMIOAPN;

	private StringBuilder JMHFHLEHEJN;

	public CharactorInformation m_CharactorInfo;

	private string JLEBPGMPPFP;

	private string IMPOIJKGLHI;

	public string m_InputContent;

	private Text ABFOCCBDLDN;

	private StringBuilder DFIDHDKKLIP;

	private Action EIECHFJDKKO;

	public List<OneConversation> m_Conversations;

	private OneConversation IFDFALIAEHM;

	[IteratorStateMachine(typeof(NDGLCHDOPOM))]
	private IEnumerator CJGIHKJIKBK(string FMBBPDFFBOA, byte[] PBJPFAKEBCI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NDGLCHDOPOM(0)
		{
			_003C_003E4__this = this,
			url = FMBBPDFFBOA,
			postBytes = PBJPFAKEBCI
		};
	}

	public ChatAITest()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void EMIPHNEDBMN(string LPKNPCOLKDJ, string DDHGDDPBEAC)
	{
		StreamWriter streamWriter = new StreamWriter(new FileStream(LPKNPCOLKDJ ?? "", FileMode.OpenOrCreate));
		streamWriter.Write(DDHGDDPBEAC);
		streamWriter.Close();
		streamWriter.Dispose();
	}

	public void NNKAFFDJLIP(Action JJKNCOLEFOO)
	{
		EIECHFJDKKO = JJKNCOLEFOO;
	}

	public void NKJGFCAPIHM(string DFLKDHIAIOB)
	{
		DFIDHDKKLIP.AppendFormat("{0}\n{1}\n\n\n", m_CharactorInfo.Name, DFLKDHIAIOB);
		ABFOCCBDLDN.text = DFIDHDKKLIP.ToString();
		JMHFHLEHEJN.AppendFormat("“{0}”{1}", DFLKDHIAIOB, JLEBPGMPPFP);
		IFDFALIAEHM.length = JMHFHLEHEJN.Length - IFDFALIAEHM.firstIndex;
		IFDFALIAEHM.textLength = DFIDHDKKLIP.Length - IFDFALIAEHM.textFirstIndex;
		m_Conversations.Add(IFDFALIAEHM);
		IFDFALIAEHM = null;
		EIECHFJDKKO?.Invoke();
	}

	public void CBDKACNIIAO()
	{
		LPGHBBNLIFA();
		if (DFIDHDKKLIP == null)
		{
			DFIDHDKKLIP = new StringBuilder();
		}
		else
		{
			DFIDHDKKLIP.Clear();
		}
		ABFOCCBDLDN.text = DFIDHDKKLIP.ToString();
	}

	private void Awake()
	{
		m_CharactorInfo = new CharactorInformation();
		m_Conversations = new List<OneConversation>();
	}

	public void LPGHBBNLIFA()
	{
		ABFOCCBDLDN = GetComponent<Text>();
		JLEBPGMPPFP = m_CharactorInfo.PlayerTitle + "：“";
		JMHFHLEHEJN = new StringBuilder(m_CharactorInfo.Name + "，性别" + ((m_CharactorInfo.Gender == POEJHNDMGCA.Female) ? "女。" : "男。") + m_CharactorInfo.Name + "，" + m_CharactorInfo.Age + "岁。" + m_CharactorInfo.Name + "，" + m_CharactorInfo.Description + "\n下面是" + m_CharactorInfo.Name + "和" + m_CharactorInfo.PlayerTitle + "的一场对话。\n" + JLEBPGMPPFP);
		IMPOIJKGLHI = "。”" + m_CharactorInfo.Name + "：";
		ABFOCCBDLDN.fontSize = 30;
		ABFOCCBDLDN.resizeTextForBestFit = true;
		ABFOCCBDLDN.resizeTextMaxSize = 40;
		FPGNOJEDGCI = true;
	}

	private void Update()
	{
		if (DBDLGMIOAPN)
		{
			ABFOCCBDLDN.text = DFIDHDKKLIP.ToString();
			DBDLGMIOAPN = false;
		}
	}

	public void FJJCEKOPMCP(string ACCIGPJMFCH)
	{
		if (KIKDCFHEFII)
		{
			return;
		}
		if (!FPGNOJEDGCI)
		{
			LPGHBBNLIFA();
		}
		if (ACCIGPJMFCH != null)
		{
			if (DFIDHDKKLIP == null)
			{
				DFIDHDKKLIP = new StringBuilder();
			}
			IFDFALIAEHM = new OneConversation();
			IFDFALIAEHM.content = ACCIGPJMFCH;
			IFDFALIAEHM.firstIndex = JMHFHLEHEJN.Length;
			IFDFALIAEHM.textFirstIndex = DFIDHDKKLIP.Length;
			DFIDHDKKLIP.AppendFormat("指挥官\n{0}\n\n", ACCIGPJMFCH);
			JMHFHLEHEJN.AppendFormat("{0}{1}", ACCIGPJMFCH, IMPOIJKGLHI);
			DBDLGMIOAPN = true;
			INKIPKFGMIG();
		}
	}

	private void INKIPKFGMIG()
	{
		if (!KIKDCFHEFII)
		{
			KIKDCFHEFII = true;
			JsonData jsonData = new JsonData();
			jsonData.set_Item("model", (JsonData)"model-b");
			jsonData.set_Item("prompt", (JsonData)JMHFHLEHEJN.ToString());
			jsonData.set_Item("necessary_prefix", (JsonData)"");
			EMIPHNEDBMN("TestJson.json", jsonData.ToJson());
			byte[] bytes = Encoding.Default.GetBytes(jsonData.ToJson());
			StartCoroutine(CJGIHKJIKBK("https://open-api.inspo.vip/open-platform/v1/text/completion", bytes));
		}
	}

	public void AEEAJBGHHLD(int JFDBEBMJNEE)
	{
		OneConversation oneConversation = m_Conversations.get_Item(JFDBEBMJNEE);
		JMHFHLEHEJN.Remove(oneConversation.firstIndex, oneConversation.length);
		DFIDHDKKLIP.Remove(oneConversation.textFirstIndex, oneConversation.textLength);
		ABFOCCBDLDN.text = DFIDHDKKLIP.ToString();
		m_Conversations.RemoveAt(JFDBEBMJNEE);
	}
}
