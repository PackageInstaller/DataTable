namespace CriWare.CriTimeline.Atom
{
	public class CriAtomClip : CriAtomClipBase
	{
		public string cueSheet;

		public string cueName;

		public CriAtomBehaviour templateBehaviour = new CriAtomBehaviour();

		public override string CueName => cueName;

		public override string AcbPath
		{
			get
			{
				CriAtomCueSheet criAtomCueSheet = GetCueSheet();
				if (string.IsNullOrEmpty(criAtomCueSheet.acbFile))
				{
					return null;
				}
				return Path.Combine(Common.streamingAssetsPath, criAtomCueSheet.acbFile);
			}
		}

		public override string AwbPath
		{
			get
			{
				CriAtomCueSheet criAtomCueSheet = GetCueSheet();
				if (string.IsNullOrEmpty(criAtomCueSheet.awbFile))
				{
					return null;
				}
				return Path.Combine(Common.streamingAssetsPath, criAtomCueSheet.awbFile);
			}
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<CriAtomBehaviour>.Create(graph, templateBehaviour);
		}

		public override CriAtomExAcb GetAcb()
		{
			return CriAtom.GetAcb(cueSheet);
		}

		private CriAtomCueSheet GetCueSheet()
		{
			return CriAtom.GetCueSheet(cueSheet);
		}

		public override void SetCueFromAtomSource(CriAtomSourceBase atomSource)
		{
			if (atomSource is CriAtomSource)
			{
				if (string.IsNullOrEmpty(cueSheet))
				{
					cueSheet = (atomSource as CriAtomSource).cueSheet;
				}
				if (string.IsNullOrEmpty(cueName))
				{
					cueName = (atomSource as CriAtomSource).cueName;
				}
			}
		}
	}
}
