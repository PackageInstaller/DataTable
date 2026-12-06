using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class MCNEIJBDNHP : Singleton<MCNEIJBDNHP>
{
	[Serializable]
	private struct LobbyPhotoHeadData
	{
		public uint id;

		public uint time;

		public string fileName;

		public byte[] hash;
	}

	[Serializable]
	private class LobbyPhotoData
	{
		public ulong id;

		public uint index;

		public List<LobbyPhotoHeadData> photoHeadDatas;

		public LobbyPhotoData()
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

	private static string HLNNKOKLGFB = GameSettingConfig.GetResourceCachePath();

	private static string FAMKGCGAJED = Path.Combine(GameSettingConfig.GetResourceCachePath(), "lpheadinfo");

	private static int LJKGGHCJFMJ = 428;

	private static int FJBNHJEDLCH = 216;

	private string HDNACBCLJLI;

	private bool PKMOINEKCNC;

	private CancellationTokenSource HBPGKMMMFIP;

	private LobbyPhotoData KGMKMDHGCCH;

	private void IJPODGDABOP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HBPGKMMMFIP = new CancellationTokenSource();
		ThreadPool.QueueUserWorkItem((object NAPOICNDPCB) =>
		{
			EIEMGKOMHAP(HBPGKMMMFIP.Token);
			HBPGKMMMFIP.Dispose();
			HBPGKMMMFIP = null;
		});
	}

	private string NAONGOLFMGL(ulong FJLPDJOIEAI)
	{
		return Path.Combine(FAMKGCGAJED, FJLPDJOIEAI.ToString());
	}

	public bool HPIFEMHEEMJ()
	{
		return PKMOINEKCNC;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(35012u, IJPODGDABOP);
	}

	public bool PLALHMFOBMM(uint IHCHOJFOAAJ)
	{
		if (!PKMOINEKCNC)
		{
			return false;
		}
		for (int i = 0; i < KGMKMDHGCCH.photoHeadDatas.Count; i++)
		{
			if (KGMKMDHGCCH.photoHeadDatas.get_Item(i).id == IHCHOJFOAAJ)
			{
				if (!HBIFJBGPBIA(KGMKMDHGCCH.photoHeadDatas.get_Item(i)))
				{
					return false;
				}
				File.Delete(Path.Combine(HDNACBCLJLI, KGMKMDHGCCH.photoHeadDatas.get_Item(i).fileName));
				string path = IHJBMHNIEHA(KGMKMDHGCCH.photoHeadDatas.get_Item(i).time);
				if (File.Exists(path))
				{
					File.Delete(path);
				}
				KGMKMDHGCCH.photoHeadDatas.RemoveAt(i);
				IDAGLNCNBKG();
				return true;
			}
		}
		return false;
	}

	public bool PMOIENENINJ(Texture2D CJIHENILCOP, out string FKJAIBBLNCA, out uint AAODBABKOBL, out string OBEPFFMHAFB, out byte[] JPBJLJKIPIP)
	{
		FKJAIBBLNCA = null;
		AAODBABKOBL = 0u;
		OBEPFFMHAFB = null;
		JPBJLJKIPIP = null;
		if (!PKMOINEKCNC)
		{
			LoggerHelper.Error("[LobbyPhoto]数据还未初始化完成，无法保存照片");
			return false;
		}
		try
		{
			byte[] array = CJIHENILCOP.EncodeToPNG();
			ulong uID = Singleton<AccountNetCmdHandler>.Instance.GetUID();
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			string text = $"{uID}_{KGMKMDHGCCH.index + 1}.png";
			LobbyPhotoHeadData item = new LobbyPhotoHeadData
			{
				id = KGMKMDHGCCH.index + 1,
				time = num,
				fileName = text
			};
			using (MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider())
			{
				item.hash = mD5CryptoServiceProvider.ComputeHash(array);
			}
			if (!Directory.Exists(HDNACBCLJLI))
			{
				Directory.CreateDirectory(HDNACBCLJLI);
			}
			FKJAIBBLNCA = Path.Combine(HDNACBCLJLI, text);
			AAODBABKOBL = num;
			OBEPFFMHAFB = text;
			JPBJLJKIPIP = array;
			File.WriteAllBytes(FKJAIBBLNCA, array);
			KGMKMDHGCCH.photoHeadDatas.Add(item);
			KGMKMDHGCCH.index++;
			IDAGLNCNBKG();
			Texture2D texture2D = new Texture2D(LJKGGHCJFMJ, FJBNHJEDLCH, TextureFormat.ARGB32, mipChain: false);
			JEEPHILFDJA(CJIHENILCOP, texture2D);
			File.WriteAllBytes(IHJBMHNIEHA(item.time), texture2D.EncodeToPNG());
			UnityEngine.Object.Destroy(texture2D);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.Message);
			return false;
		}
		return true;
	}

	public bool PJNALKPJIKK()
	{
		if (!PKMOINEKCNC)
		{
			return false;
		}
		for (int i = 0; i < KGMKMDHGCCH.photoHeadDatas.Count; i++)
		{
			if (HBIFJBGPBIA(KGMKMDHGCCH.photoHeadDatas.get_Item(i)))
			{
				File.Delete(Path.Combine(HDNACBCLJLI, KGMKMDHGCCH.photoHeadDatas.get_Item(i).fileName));
				string path = IHJBMHNIEHA(KGMKMDHGCCH.photoHeadDatas.get_Item(i).time);
				if (File.Exists(path))
				{
					File.Delete(path);
				}
			}
		}
		KGMKMDHGCCH.photoHeadDatas.Clear();
		IDAGLNCNBKG();
		return true;
	}

	private void KGGCADFDLNM()
	{
		if (HBPGKMMMFIP != null)
		{
			HBPGKMMMFIP.Cancel();
			HBPGKMMMFIP.Dispose();
			HBPGKMMMFIP = null;
		}
	}

	public bool JGFHGGFIKPF(uint IHCHOJFOAAJ, Texture2D AOADCNPBNJH)
	{
		if (AOADCNPBNJH == null)
		{
			return false;
		}
		if (!PKMOINEKCNC)
		{
			return false;
		}
		for (int i = 0; i < KGMKMDHGCCH.photoHeadDatas.Count; i++)
		{
			if (KGMKMDHGCCH.photoHeadDatas.get_Item(i).id == IHCHOJFOAAJ)
			{
				if (!HBIFJBGPBIA(KGMKMDHGCCH.photoHeadDatas.get_Item(i)))
				{
					return false;
				}
				string text = IHJBMHNIEHA(KGMKMDHGCCH.photoHeadDatas.get_Item(i).time);
				if (IIJMFFDCEDP(text, AOADCNPBNJH))
				{
					return true;
				}
				if (IIJMFFDCEDP(Path.Combine(HDNACBCLJLI, KGMKMDHGCCH.photoHeadDatas.get_Item(i).fileName), AOADCNPBNJH))
				{
					Texture2D texture2D = new Texture2D(LJKGGHCJFMJ, FJBNHJEDLCH, TextureFormat.ARGB32, mipChain: false);
					JEEPHILFDJA(AOADCNPBNJH, texture2D);
					byte[] array = texture2D.EncodeToPNG();
					File.WriteAllBytes(text, array);
					UnityEngine.Object.Destroy(texture2D);
					return AOADCNPBNJH.LoadImage(array);
				}
				return false;
			}
		}
		return false;
	}

	public void DHANMJGGAFN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, IJPODGDABOP);
		PKMOINEKCNC = false;
	}

	private bool IIJMFFDCEDP(string FBIHLBMACFJ, Texture2D AOADCNPBNJH)
	{
		if (AOADCNPBNJH == null)
		{
			return false;
		}
		if (File.Exists(FBIHLBMACFJ))
		{
			byte[] data = File.ReadAllBytes(FBIHLBMACFJ);
			return AOADCNPBNJH.LoadImage(data);
		}
		return false;
	}

	[CompilerGenerated]
	private void GPIPFHGPMDH(object NAPOICNDPCB)
	{
		EIEMGKOMHAP(HBPGKMMMFIP.Token);
		HBPGKMMMFIP.Dispose();
		HBPGKMMMFIP = null;
	}

	private bool EHDNBAILGJI(LobbyPhotoData HHMHPFGICKA)
	{
		bool result = true;
		using MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		for (int num = HHMHPFGICKA.photoHeadDatas.Count - 1; num >= 0; num--)
		{
			LobbyPhotoHeadData lobbyPhotoHeadData = HHMHPFGICKA.photoHeadDatas.get_Item(num);
			string path = Path.Combine(HDNACBCLJLI, lobbyPhotoHeadData.fileName);
			if (!File.Exists(path))
			{
				HHMHPFGICKA.photoHeadDatas.RemoveAt(num);
				result = false;
			}
			else
			{
				byte[] fBAIHBFDFPI = mD5CryptoServiceProvider.ComputeHash(File.ReadAllBytes(path));
				if (!HLHNNNCNNDI(fBAIHBFDFPI, lobbyPhotoHeadData.hash))
				{
					HHMHPFGICKA.photoHeadDatas.RemoveAt(num);
					result = false;
				}
			}
		}
		return result;
	}

	private bool HBIFJBGPBIA(LobbyPhotoHeadData DMLAAAJAFLL)
	{
		if (!File.Exists(Path.Combine(HDNACBCLJLI, DMLAAAJAFLL.fileName)))
		{
			return false;
		}
		using MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] fBAIHBFDFPI = mD5CryptoServiceProvider.ComputeHash(File.ReadAllBytes(Path.Combine(HDNACBCLJLI, DMLAAAJAFLL.fileName)));
		return HLHNNNCNNDI(fBAIHBFDFPI, DMLAAAJAFLL.hash);
	}

	public void MLGGHDCNIFB()
	{
		string text = PHJIJGLDMJG();
		if (string.IsNullOrEmpty(text))
		{
			LoggerHelper.Error("[LobbyHelper]数据还未初始化");
			return;
		}
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		Application.OpenURL(text);
	}

	public string PHJIJGLDMJG()
	{
		if (!PKMOINEKCNC)
		{
			return string.Empty;
		}
		return HDNACBCLJLI;
	}

	private void JEEPHILFDJA(Texture2D PDEFPMNIPBP, Texture2D HAICBBIGHDA)
	{
		if (!(PDEFPMNIPBP == null))
		{
			int width = HAICBBIGHDA.width;
			int height = HAICBBIGHDA.height;
			RenderTexture temporary = RenderTexture.GetTemporary(width, height);
			Graphics.Blit(PDEFPMNIPBP, temporary);
			RenderTexture.active = temporary;
			HAICBBIGHDA.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
			HAICBBIGHDA.Apply();
			RenderTexture.active = null;
			RenderTexture.ReleaseTemporary(temporary);
		}
	}

	private void IDAGLNCNBKG()
	{
		if (!Directory.Exists(FAMKGCGAJED))
		{
			Directory.CreateDirectory(FAMKGCGAJED);
		}
		try
		{
			using FileStream fileStream = new FileStream(NAONGOLFMGL(KGMKMDHGCCH.id), FileMode.Create);
			using StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.UTF8);
			streamWriter.Write(JsonUtility.ToJson(KGMKMDHGCCH));
			streamWriter.Close();
			fileStream.Close();
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.Message);
		}
	}

	private void EIEMGKOMHAP(CancellationToken KBCBJCNJBBA)
	{
		PKMOINEKCNC = false;
		ulong uID = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		if (KBCBJCNJBBA.IsCancellationRequested)
		{
			return;
		}
		HDNACBCLJLI = Path.Combine(HLNNKOKLGFB, $"{uID}_lobby_photo");
		string path = NAONGOLFMGL(uID);
		LobbyPhotoData lobbyPhotoData = null;
		if (File.Exists(path))
		{
			try
			{
				using (FileStream fileStream = new FileStream(path, FileMode.Open))
				{
					using (StreamReader streamReader = new StreamReader(fileStream, Encoding.UTF8))
					{
						if (KBCBJCNJBBA.IsCancellationRequested)
						{
							return;
						}
						lobbyPhotoData = JsonUtility.FromJson<LobbyPhotoData>(streamReader.ReadToEnd());
						streamReader.Close();
					}
					fileStream.Close();
				}
				if (KBCBJCNJBBA.IsCancellationRequested)
				{
					return;
				}
				EHDNBAILGJI(lobbyPhotoData);
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.Message);
				lobbyPhotoData = new LobbyPhotoData();
				lobbyPhotoData.id = uID;
				lobbyPhotoData.photoHeadDatas = new List<LobbyPhotoHeadData>();
			}
		}
		else
		{
			if (KBCBJCNJBBA.IsCancellationRequested)
			{
				return;
			}
			lobbyPhotoData = new LobbyPhotoData();
			lobbyPhotoData.id = uID;
			lobbyPhotoData.photoHeadDatas = new List<LobbyPhotoHeadData>();
		}
		if (!KBCBJCNJBBA.IsCancellationRequested)
		{
			KGMKMDHGCCH = lobbyPhotoData;
			if (!KBCBJCNJBBA.IsCancellationRequested)
			{
				PKMOINEKCNC = true;
			}
		}
	}

	public void HIEEPMPIBJD()
	{
		KGGCADFDLNM();
		PKMOINEKCNC = false;
	}

	private string IHJBMHNIEHA(uint LMPKNNDBFFF)
	{
		return Path.Combine(FAMKGCGAJED, LMPKNNDBFFF.ToString());
	}

	public int NKKPCGDPDJE()
	{
		if (!PKMOINEKCNC)
		{
			return 0;
		}
		return KGMKMDHGCCH.photoHeadDatas.Count;
	}

	public bool LMKCKMCFBPK(uint IHCHOJFOAAJ, Texture2D AOADCNPBNJH)
	{
		if (AOADCNPBNJH == null)
		{
			return false;
		}
		if (!PKMOINEKCNC)
		{
			return false;
		}
		for (int i = 0; i < KGMKMDHGCCH.photoHeadDatas.Count; i++)
		{
			if (KGMKMDHGCCH.photoHeadDatas.get_Item(i).id == IHCHOJFOAAJ)
			{
				if (!HBIFJBGPBIA(KGMKMDHGCCH.photoHeadDatas.get_Item(i)))
				{
					return false;
				}
				return IIJMFFDCEDP(Path.Combine(HDNACBCLJLI, KGMKMDHGCCH.photoHeadDatas.get_Item(i).fileName), AOADCNPBNJH);
			}
		}
		return false;
	}

	private bool HLHNNNCNNDI(byte[] FBAIHBFDFPI, byte[] KGLEDBMNDKK)
	{
		if (FBAIHBFDFPI.Length != KGLEDBMNDKK.Length)
		{
			return false;
		}
		for (int i = 0; i < FBAIHBFDFPI.Length; i++)
		{
			if (FBAIHBFDFPI[i] != KGLEDBMNDKK[i])
			{
				return false;
			}
		}
		return true;
	}

	public List<uint> GMMECOLNADP()
	{
		if (PKMOINEKCNC)
		{
			List<uint> list = new List<uint>(KGMKMDHGCCH.photoHeadDatas.Count);
			for (int i = 0; i < KGMKMDHGCCH.photoHeadDatas.Count; i++)
			{
				list.Add(KGMKMDHGCCH.photoHeadDatas.get_Item(i).id);
			}
			return list;
		}
		return new List<uint>();
	}
}
