using System.Runtime.CompilerServices;
using UnityEngine;

namespace HT.Framework;

[DisallowMultipleComponent]
public abstract class DebugModuleBase<T, H> : DzMonoDebugBase<T>, HGPKPAFPJKJ where T : MonoBehaviour where H : class, EBBKKBJBCFD
{
	[CompilerGenerated]
	private readonly int DACFNNJGBMJ__BackingField;

	[CompilerGenerated]
	private H GDDPCPCGBLH__BackingField;

	public virtual int GMMDDKGEFAI
	{
		[CompilerGenerated]
		get
		{
			return DACFNNJGBMJ__BackingField;
		}
	}

	protected H PEGPEAJNLFF
	{
		[CompilerGenerated]
		get
		{
			return GDDPCPCGBLH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GDDPCPCGBLH__BackingField = value;
		}
	}

	private void OnDestroy()
	{
		BINIAANHKLG();
	}

	public virtual void FAGHHFMMNLH()
	{
		if (PEGPEAJNLFF != null)
		{
			PEGPEAJNLFF.FAGHHFMMNLH();
		}
	}

	private void Update()
	{
		LKOLLIOIEBI();
	}

	public virtual void JNGEEGEOFCI()
	{
		if (PEGPEAJNLFF != null)
		{
			PEGPEAJNLFF.JNGEEGEOFCI();
		}
	}

	private void Start()
	{
		BAPHLNLAKKL();
	}

	private void OnApplicationPause(bool BADKBOIFAAO)
	{
		if (BADKBOIFAAO)
		{
			HEAHGBMBIPL();
		}
		else
		{
			JNGEEGEOFCI();
		}
	}

	private void Awake()
	{
		FAGHHFMMNLH();
	}

	public virtual void BINIAANHKLG()
	{
		if (PEGPEAJNLFF != null)
		{
			PEGPEAJNLFF.BINIAANHKLG();
		}
	}

	public virtual void BAPHLNLAKKL()
	{
		if (PEGPEAJNLFF != null)
		{
			PEGPEAJNLFF.BAPHLNLAKKL();
		}
	}

	public virtual void HEAHGBMBIPL()
	{
		if (PEGPEAJNLFF != null)
		{
			PEGPEAJNLFF.HEAHGBMBIPL();
		}
	}

	public virtual void LKOLLIOIEBI()
	{
		if (PEGPEAJNLFF != null)
		{
			PEGPEAJNLFF.LKOLLIOIEBI();
		}
	}
}
