using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class ADBNHGLGCPC : OIDHGFNNGGL
{
	[CompilerGenerated]
	private sealed class MFJDHJEBBIJ
	{
		public EGEBICHCFIF config;

		public MFJDHJEBBIJ()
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

		internal void GPEDHCFNGOH(NativeGallery.Permission permission)
		{
			if (permission == NativeGallery.Permission.Denied)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802658));
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(5010u, null, config.PEPBEAFNFPJ);
		}
	}

	public float IJILLMPIOLP(EGEBICHCFIF OHOBGIGFMNL)
	{
		return Singleton<GCHHAENGHKG>.Instance.NNDMKDCAFBN ? 1 : 0;
	}

	public ADBNHGLGCPC()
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

	public bool BKMHMDGCDIF(EGEBICHCFIF OHOBGIGFMNL)
	{
		return true;
	}

	public void PHFHIEMKNMH(EGEBICHCFIF OHOBGIGFMNL, float IMBDBDFDNLH)
	{
		MFJDHJEBBIJ CS_0024_003C_003E8__locals3 = new MFJDHJEBBIJ();
		CS_0024_003C_003E8__locals3.config = OHOBGIGFMNL;
		if (Singleton<GCHHAENGHKG>.Instance.NNDMKDCAFBN)
		{
			LoggerHelper.Info("UICommonSettingRowBuilder NetCmdLobbyPictureManagement.Instance.IsGalleryPermissionGranted");
			Singleton<GCHHAENGHKG>.Instance.MFBDCMBGLLP();
		}
		else
		{
			LoggerHelper.Info("UICommonSettingRowBuilder !NetCmdLobbyPictureManagement.Instance.IsGalleryPermissionGranted");
			NativeGallery.RequestPermissionAsync((NativeGallery.Permission permission) =>
			{
				if (permission == NativeGallery.Permission.Denied)
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802658));
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(5010u, null, CS_0024_003C_003E8__locals3.config.PEPBEAFNFPJ);
			}, NativeGallery.PermissionType.Write, NativeGallery.MediaType.Image);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(5010u, null, CS_0024_003C_003E8__locals3.config.PEPBEAFNFPJ);
	}
}
