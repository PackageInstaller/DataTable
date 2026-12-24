namespace uLipSync.Debugging
{
	public class DebugAudioPlayer : MonoBehaviour
	{
		public string directory;

		private bool _isNewClipSet;

		private AudioClip _newClip;

		public AudioClip newClip
		{
			get
			{
				return _newClip;
			}
			set
			{
				_newClip = value;
				_isNewClipSet = true;
			}
		}

		private void Update()
		{
			if (_isNewClipSet)
			{
				_isNewClipSet = false;
				AudioSource component = GetComponent<AudioSource>();
				if ((bool)component)
				{
					component.Stop();
					component.clip = _newClip;
					component.Play();
				}
			}
		}
	}
}
