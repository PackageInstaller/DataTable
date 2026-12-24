namespace uLipSync.Debugging
{
	[RequireComponent(typeof(uLipSync))]
	public class DebugDump : MonoBehaviour
	{
		public string prefix = "";

		public string dataFile = "data.csv";

		public string spectrumFile = "spectrum.csv";

		public string melSpectrumFile = "mel-spectrum.csv";

		public string melCepstrumFile = "mel-cepstrum.csv";

		public string mfccFile = "mfcc.csv";

		public uLipSync lipsync { get; private set; }

		private void Start()
		{
			lipsync = GetComponent<uLipSync>();
		}

		public void DumpAll()
		{
			DumpData();
			DumpSpectrum();
			DumpMelSpectrum();
			DumpMelCepstrum();
			DumpMfcc();
		}

		public void DumpData()
		{
		}

		public void DumpSpectrum()
		{
		}

		public void DumpMelSpectrum()
		{
		}

		public void DumpMelCepstrum()
		{
		}

		public void DumpMfcc()
		{
		}
	}
}
