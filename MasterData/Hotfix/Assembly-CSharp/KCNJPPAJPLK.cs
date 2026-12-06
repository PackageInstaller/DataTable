using System;
using System.Runtime.CompilerServices;
using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;

public class KCNJPPAJPLK : MHBKGGJEDMD
{
	[CompilerGenerated]
	private sealed class BOKJJDJHPCC
	{
		public AVG3DEngine engine;

		public KCNJPPAJPLK _003C_003E4__this;

		public Action _003C_003E9__2;

		public Action<object> _003C_003E9__1;

		public BOKJJDJHPCC()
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

		internal void NPIFLHCGGED(object o)
		{
			engine.JFMGJDABEPB.CCCEDIBMMAM(_003C_003E4__this.FPCCDMFAOPC, () =>
			{
				_003C_003E4__this.FIBAOGLLHMD = false;
			});
		}

		internal void AILBINNOELI()
		{
			_003C_003E4__this.FIBAOGLLHMD = false;
		}

		internal void JJBCKOIFLGH()
		{
			if (engine.HFHHKHIGFJG.EJGMOKEEEKB)
			{
				_003C_003E4__this.FIBAOGLLHMD = false;
				return;
			}
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(_003C_003E4__this.NAAOGGKMHLI, (object o) =>
			{
				engine.JFMGJDABEPB.CCCEDIBMMAM(_003C_003E4__this.FPCCDMFAOPC, () =>
				{
					_003C_003E4__this.FIBAOGLLHMD = false;
				});
			});
		}
	}

	private AVG3DCommand_BlackScreen FHIEIDCKDLM;

	public float AILCFMBEOKJ;

	public float NAAOGGKMHLI;

	public float FPCCDMFAOPC;

	private bool FIBAOGLLHMD;

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		if (base.KOKDAPHLDLA(KABEFJGNOMD))
		{
			return true;
		}
		return FIBAOGLLHMD;
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		BOKJJDJHPCC CS_0024_003C_003E8__locals10 = new BOKJJDJHPCC();
		CS_0024_003C_003E8__locals10.engine = KABEFJGNOMD;
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		FIBAOGLLHMD = true;
		base.IDELALHLBFE(CS_0024_003C_003E8__locals10.engine);
		if (CMIOCMOILCK)
		{
			FIBAOGLLHMD = false;
			return;
		}
		CS_0024_003C_003E8__locals10.engine.JFMGJDABEPB.AKPGFBCHOBE(AILCFMBEOKJ, () =>
		{
			if (CS_0024_003C_003E8__locals10.engine.HFHHKHIGFJG.EJGMOKEEEKB)
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.FIBAOGLLHMD = false;
			}
			else
			{
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals10._003C_003E4__this.NAAOGGKMHLI, (object o) =>
				{
					CS_0024_003C_003E8__locals10.engine.JFMGJDABEPB.CCCEDIBMMAM(CS_0024_003C_003E8__locals10._003C_003E4__this.FPCCDMFAOPC, () =>
					{
						CS_0024_003C_003E8__locals10._003C_003E4__this.FIBAOGLLHMD = false;
					});
				});
			}
		});
	}

	public KCNJPPAJPLK(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			FHIEIDCKDLM = KILDIENPFIK as AVG3DCommand_BlackScreen;
			AILCFMBEOKJ = FHIEIDCKDLM.fadeInDuration;
			NAAOGGKMHLI = FHIEIDCKDLM.blackScreenDuration;
			FPCCDMFAOPC = FHIEIDCKDLM.fadeOutDuration;
		}
	}
}
