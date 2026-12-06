using System;
using System.IO;
using System.Runtime.CompilerServices;
using LogEngine;

public class FIILMHHNJKP : ANMBJPNCFOB
{
	[CompilerGenerated]
	private int FKIMPJPBBAA__BackingField;

	public int BBHNAIEALAD
	{
		[CompilerGenerated]
		get
		{
			return FKIMPJPBBAA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FKIMPJPBBAA__BackingField = value;
		}
	}

	protected override void GMCLLBHDDGA()
	{
		ResUtils.LDFLAPFAGKJ(BBHNAIEALAD, ResUtils.KMEPOBHIEGG.Finish);
		base.GMCLLBHDDGA();
	}

	public override void FLKHFKCODLD()
	{
		base.FLKHFKCODLD();
	}

	public void OMEDGANCCKM()
	{
		ResUtils.LDFLAPFAGKJ(BBHNAIEALAD, ResUtils.KMEPOBHIEGG.Downloading);
	}

	public override void LPGHBBNLIFA()
	{
		DPCMKELPGFE = DIIJJEMBOJK.DownloadPreDownloadRes;
		OLEKLGOMEEK.Enqueue(new NFEHDAJGJLJ(this));
		OLEKLGOMEEK.Enqueue(new MEFKCJFOFPJ(this));
		OLEKLGOMEEK.Enqueue(new JEIFEEOBOCC(this));
		OLEKLGOMEEK.Enqueue(new DJOBLEFIAKB(this));
	}

	public override void EBKCLCBFKAL()
	{
		base.EBKCLCBFKAL();
		try
		{
			string path = ResUtils.CJKFDPLKFIL();
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
			ResUtils.LDFLAPFAGKJ(BBHNAIEALAD, ResUtils.KMEPOBHIEGG.None);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("CleanDownloadedFiles error: " + ex.Message);
		}
	}
}
