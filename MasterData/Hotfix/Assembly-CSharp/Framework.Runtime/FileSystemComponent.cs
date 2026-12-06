using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace Framework.Runtime;

[DisallowMultipleComponent]
public sealed class FileSystemComponent : FrameworkComponent
{
	private EJLNEDMAALJ NDMONJPMINP;

	[SerializeField]
	private string m_FileSystemHelperTypeName = "Framework.Runtime.DefaultFileSystemHelper";

	[SerializeField]
	private FileSystemHelperBase m_CustomFileSystemHelper;

	public int PLOJGEPEHHL => NDMONJPMINP.PLOJGEPEHHL;

	public JBMGDGGGIDD MNGBBACHPLM(string LAIGGDHAOMK)
	{
		return NDMONJPMINP.MNGBBACHPLM(LAIGGDHAOMK);
	}

	private void Start()
	{
	}

	public JBMGDGGGIDD CHNGNFIBBGG(string LAIGGDHAOMK, EGBIDPMOOIH KFAPJKBMCHH)
	{
		return NDMONJPMINP.CHNGNFIBBGG(LAIGGDHAOMK, KFAPJKBMCHH);
	}

	public JBMGDGGGIDD[] OHNIMMJFPNL()
	{
		return NDMONJPMINP.OHNIMMJFPNL();
	}

	public void OHNIMMJFPNL(List<JBMGDGGGIDD> JNPKKNPHAOK)
	{
		NDMONJPMINP.OHNIMMJFPNL(JNPKKNPHAOK);
	}

	public void EHELIGCLBBL(JBMGDGGGIDD KLNHMEDOAFO, bool JPBKGJINIHD)
	{
		NDMONJPMINP.EHELIGCLBBL(KLNHMEDOAFO, JPBKGJINIHD);
	}

	protected override void Awake()
	{
		base.Awake();
		NDMONJPMINP = Singleton<NGHOHJADLIO>.Instance;
		if (NDMONJPMINP == null)
		{
			LoggerHelper.Error("File system manager is invalid.");
			return;
		}
		FileSystemHelperBase component = new GameObject("FileSystem Helper", typeof(DefaultFileSystemHelper)).GetComponent<FileSystemHelperBase>();
		if (component == null)
		{
			LoggerHelper.Error("Can not create fileSystem helper.");
			return;
		}
		Transform transform = component.transform;
		transform.SetParent(base.transform);
		transform.localScale = Vector3.one;
		NDMONJPMINP.ONBJIEAGOFE(component);
	}

	public JBMGDGGGIDD PGGGLEJCDLD(string LAIGGDHAOMK, EGBIDPMOOIH KFAPJKBMCHH, int LLLPDEAEIHF, int BIDECOOCPDN)
	{
		return NDMONJPMINP.PGGGLEJCDLD(LAIGGDHAOMK, KFAPJKBMCHH, LLLPDEAEIHF, BIDECOOCPDN);
	}

	public bool JPFBONPICNN(string LAIGGDHAOMK)
	{
		return NDMONJPMINP.JPFBONPICNN(LAIGGDHAOMK);
	}
}
