namespace Slate
{
	[ExecuteInEditMode]
	public class DirectorGUI : MonoBehaviour
	{
		public delegate void SubtitlesGUIDelegate(string text, Color color);

		public delegate void TextOverlayGUIDelegate(string text, Color color, float size, TextAnchor alignment, Vector2 position);

		public delegate void ImageOverlayGUIDelegate(UnityEngine.Texture texture, Color color, Vector2 scale, Vector2 position);

		public delegate void ScreenFadeGUIDelegate(Color color);

		public delegate void LetterboxGUIDelegate(float completion);

		public delegate void CameraDissolveDelegate(UnityEngine.Texture texture, float completion);

		[CompilerGenerated]
		private static SubtitlesGUIDelegate m_OnSubtitlesGUI;

		[CompilerGenerated]
		private static TextOverlayGUIDelegate m_OnTextOverlayGUI;

		[CompilerGenerated]
		private static ImageOverlayGUIDelegate m_OnImageOverlayGUI;

		[CompilerGenerated]
		private static ScreenFadeGUIDelegate m_OnScreenFadeGUI;

		[CompilerGenerated]
		private static LetterboxGUIDelegate m_OnLetterboxGUI;

		[CompilerGenerated]
		private static CameraDissolveDelegate m_OnCameraDissolve;

		[CompilerGenerated]
		private static Action m_OnGUIEnable;

		[CompilerGenerated]
		private static Action m_OnGUIDisable;

		[CompilerGenerated]
		private static Action m_OnGUIUpdate;

		[NonSerialized]
		private static DirectorGUI _current;

		public static DirectorGUI current
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						_current = UnityEngine.Object.FindObjectOfType<DirectorGUI>();
						break;
					default:
						if ((UnityEngine.Object)(_current) == (UnityEngine.Object)(null))
						{
							goto IL_002f;
						}
						break;
					}
					break;
					IL_002f:
					num = 1;
				}
				return _current;
			}
		}

		public static Color lastFadeColor { get; private set; }

		public static event SubtitlesGUIDelegate OnSubtitlesGUI
		{
			[CompilerGenerated]
			add
			{
				SubtitlesGUIDelegate subtitlesGUIDelegate = DirectorGUI.m_OnSubtitlesGUI;
				while (true)
				{
					switch (0)
					{
					}
					SubtitlesGUIDelegate subtitlesGUIDelegate2 = subtitlesGUIDelegate;
					SubtitlesGUIDelegate value2 = (SubtitlesGUIDelegate)Delegate.Combine(subtitlesGUIDelegate2, value);
					subtitlesGUIDelegate = Interlocked.CompareExchange(ref DirectorGUI.m_OnSubtitlesGUI, value2, subtitlesGUIDelegate2);
					if ((object)subtitlesGUIDelegate == subtitlesGUIDelegate2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				SubtitlesGUIDelegate subtitlesGUIDelegate = DirectorGUI.m_OnSubtitlesGUI;
				while (true)
				{
					switch (0)
					{
					}
					SubtitlesGUIDelegate subtitlesGUIDelegate2 = subtitlesGUIDelegate;
					SubtitlesGUIDelegate value2 = (SubtitlesGUIDelegate)Delegate.Remove(subtitlesGUIDelegate2, value);
					subtitlesGUIDelegate = Interlocked.CompareExchange(ref DirectorGUI.m_OnSubtitlesGUI, value2, subtitlesGUIDelegate2);
					if ((object)subtitlesGUIDelegate == subtitlesGUIDelegate2)
					{
						return;
					}
				}
			}
		}

		public static event TextOverlayGUIDelegate OnTextOverlayGUI
		{
			[CompilerGenerated]
			add
			{
				TextOverlayGUIDelegate textOverlayGUIDelegate = DirectorGUI.m_OnTextOverlayGUI;
				while (true)
				{
					switch (0)
					{
					}
					TextOverlayGUIDelegate textOverlayGUIDelegate2 = textOverlayGUIDelegate;
					TextOverlayGUIDelegate value2 = (TextOverlayGUIDelegate)Delegate.Combine(textOverlayGUIDelegate2, value);
					textOverlayGUIDelegate = Interlocked.CompareExchange(ref DirectorGUI.m_OnTextOverlayGUI, value2, textOverlayGUIDelegate2);
					if ((object)textOverlayGUIDelegate == textOverlayGUIDelegate2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				TextOverlayGUIDelegate textOverlayGUIDelegate = DirectorGUI.m_OnTextOverlayGUI;
				while (true)
				{
					switch (0)
					{
					}
					TextOverlayGUIDelegate textOverlayGUIDelegate2 = textOverlayGUIDelegate;
					TextOverlayGUIDelegate value2 = (TextOverlayGUIDelegate)Delegate.Remove(textOverlayGUIDelegate2, value);
					textOverlayGUIDelegate = Interlocked.CompareExchange(ref DirectorGUI.m_OnTextOverlayGUI, value2, textOverlayGUIDelegate2);
					if ((object)textOverlayGUIDelegate == textOverlayGUIDelegate2)
					{
						return;
					}
				}
			}
		}

		public static event ImageOverlayGUIDelegate OnImageOverlayGUI
		{
			[CompilerGenerated]
			add
			{
				ImageOverlayGUIDelegate imageOverlayGUIDelegate = DirectorGUI.m_OnImageOverlayGUI;
				while (true)
				{
					switch (0)
					{
					}
					ImageOverlayGUIDelegate imageOverlayGUIDelegate2 = imageOverlayGUIDelegate;
					ImageOverlayGUIDelegate value2 = (ImageOverlayGUIDelegate)Delegate.Combine(imageOverlayGUIDelegate2, value);
					imageOverlayGUIDelegate = Interlocked.CompareExchange(ref DirectorGUI.m_OnImageOverlayGUI, value2, imageOverlayGUIDelegate2);
					if ((object)imageOverlayGUIDelegate == imageOverlayGUIDelegate2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				ImageOverlayGUIDelegate imageOverlayGUIDelegate = DirectorGUI.m_OnImageOverlayGUI;
				while (true)
				{
					switch (0)
					{
					}
					ImageOverlayGUIDelegate imageOverlayGUIDelegate2 = imageOverlayGUIDelegate;
					ImageOverlayGUIDelegate value2 = (ImageOverlayGUIDelegate)Delegate.Remove(imageOverlayGUIDelegate2, value);
					imageOverlayGUIDelegate = Interlocked.CompareExchange(ref DirectorGUI.m_OnImageOverlayGUI, value2, imageOverlayGUIDelegate2);
					if ((object)imageOverlayGUIDelegate == imageOverlayGUIDelegate2)
					{
						return;
					}
				}
			}
		}

		public static event ScreenFadeGUIDelegate OnScreenFadeGUI
		{
			[CompilerGenerated]
			add
			{
				ScreenFadeGUIDelegate screenFadeGUIDelegate = DirectorGUI.m_OnScreenFadeGUI;
				while (true)
				{
					switch (0)
					{
					}
					ScreenFadeGUIDelegate screenFadeGUIDelegate2 = screenFadeGUIDelegate;
					ScreenFadeGUIDelegate value2 = (ScreenFadeGUIDelegate)Delegate.Combine(screenFadeGUIDelegate2, value);
					screenFadeGUIDelegate = Interlocked.CompareExchange(ref DirectorGUI.m_OnScreenFadeGUI, value2, screenFadeGUIDelegate2);
					if ((object)screenFadeGUIDelegate == screenFadeGUIDelegate2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				ScreenFadeGUIDelegate screenFadeGUIDelegate = DirectorGUI.m_OnScreenFadeGUI;
				while (true)
				{
					switch (0)
					{
					}
					ScreenFadeGUIDelegate screenFadeGUIDelegate2 = screenFadeGUIDelegate;
					ScreenFadeGUIDelegate value2 = (ScreenFadeGUIDelegate)Delegate.Remove(screenFadeGUIDelegate2, value);
					screenFadeGUIDelegate = Interlocked.CompareExchange(ref DirectorGUI.m_OnScreenFadeGUI, value2, screenFadeGUIDelegate2);
					if ((object)screenFadeGUIDelegate == screenFadeGUIDelegate2)
					{
						return;
					}
				}
			}
		}

		public static event LetterboxGUIDelegate OnLetterboxGUI
		{
			[CompilerGenerated]
			add
			{
				LetterboxGUIDelegate letterboxGUIDelegate = DirectorGUI.m_OnLetterboxGUI;
				while (true)
				{
					switch (0)
					{
					}
					LetterboxGUIDelegate letterboxGUIDelegate2 = letterboxGUIDelegate;
					LetterboxGUIDelegate value2 = (LetterboxGUIDelegate)Delegate.Combine(letterboxGUIDelegate2, value);
					letterboxGUIDelegate = Interlocked.CompareExchange(ref DirectorGUI.m_OnLetterboxGUI, value2, letterboxGUIDelegate2);
					if ((object)letterboxGUIDelegate == letterboxGUIDelegate2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				LetterboxGUIDelegate letterboxGUIDelegate = DirectorGUI.m_OnLetterboxGUI;
				while (true)
				{
					switch (0)
					{
					}
					LetterboxGUIDelegate letterboxGUIDelegate2 = letterboxGUIDelegate;
					LetterboxGUIDelegate value2 = (LetterboxGUIDelegate)Delegate.Remove(letterboxGUIDelegate2, value);
					letterboxGUIDelegate = Interlocked.CompareExchange(ref DirectorGUI.m_OnLetterboxGUI, value2, letterboxGUIDelegate2);
					if ((object)letterboxGUIDelegate == letterboxGUIDelegate2)
					{
						return;
					}
				}
			}
		}

		public static event CameraDissolveDelegate OnCameraDissolve
		{
			[CompilerGenerated]
			add
			{
				CameraDissolveDelegate cameraDissolveDelegate = DirectorGUI.m_OnCameraDissolve;
				while (true)
				{
					switch (0)
					{
					}
					CameraDissolveDelegate cameraDissolveDelegate2 = cameraDissolveDelegate;
					CameraDissolveDelegate value2 = (CameraDissolveDelegate)Delegate.Combine(cameraDissolveDelegate2, value);
					cameraDissolveDelegate = Interlocked.CompareExchange(ref DirectorGUI.m_OnCameraDissolve, value2, cameraDissolveDelegate2);
					if ((object)cameraDissolveDelegate == cameraDissolveDelegate2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				CameraDissolveDelegate cameraDissolveDelegate = DirectorGUI.m_OnCameraDissolve;
				while (true)
				{
					switch (0)
					{
					}
					CameraDissolveDelegate cameraDissolveDelegate2 = cameraDissolveDelegate;
					CameraDissolveDelegate value2 = (CameraDissolveDelegate)Delegate.Remove(cameraDissolveDelegate2, value);
					cameraDissolveDelegate = Interlocked.CompareExchange(ref DirectorGUI.m_OnCameraDissolve, value2, cameraDissolveDelegate2);
					if ((object)cameraDissolveDelegate == cameraDissolveDelegate2)
					{
						return;
					}
				}
			}
		}

		public static event Action OnGUIEnable
		{
			[CompilerGenerated]
			add
			{
				Action action = DirectorGUI.m_OnGUIEnable;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref DirectorGUI.m_OnGUIEnable, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action action = DirectorGUI.m_OnGUIEnable;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref DirectorGUI.m_OnGUIEnable, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		public static event Action OnGUIDisable
		{
			[CompilerGenerated]
			add
			{
				Action action = DirectorGUI.m_OnGUIDisable;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref DirectorGUI.m_OnGUIDisable, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action action = DirectorGUI.m_OnGUIDisable;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref DirectorGUI.m_OnGUIDisable, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		public static event Action OnGUIUpdate
		{
			[CompilerGenerated]
			add
			{
				Action action = DirectorGUI.m_OnGUIUpdate;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref DirectorGUI.m_OnGUIUpdate, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action action = DirectorGUI.m_OnGUIUpdate;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref DirectorGUI.m_OnGUIUpdate, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		private void Awake()
		{
						goto __obf_state_279_default;
			__obf_state_279_1:
				if ((UnityEngine.Object)(_current) != (UnityEngine.Object)(this))
				{
					goto __obf_state_279_2;
				}
				goto IL_006a;
			__obf_state_279_default:
				if ((UnityEngine.Object)(_current) != (UnityEngine.Object)(null))
				{
					goto __obf_state_279_1;
				}
				goto IL_006a;
			__obf_state_279_2:
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(this));
				return;
			__obf_state_279_0:
				{
					_current = this;
					return;
				}
			IL_006a:
				goto __obf_state_279_0;


		}

		private void OnEnable()
		{
			if (DirectorGUI.m_OnGUIEnable != null)
			{
				DirectorGUI.m_OnGUIEnable();
			}
		}

		private void OnDisable()
		{
			switch (0)
			{
			}
			DirectorGUI.UpdateDissolve((UnityEngine.Texture)(null), (1913848805));
			DirectorGUI.UpdateLetterbox((1913848805));
			DirectorGUI.UpdateFade((Color.clear));
			DirectorGUI.UpdateSubtitles((string)(null), (Color.clear));
			DirectorGUI.UpdateOverlayText((string)(null), (Color.clear), (1913848805), (TextAnchor)(0), (Vector2.zero));
			DirectorGUI.UpdateOverlayImage((UnityEngine.Texture)(null), (Color.clear), (Vector2.zero), (Vector2.zero));
			if (DirectorGUI.m_OnGUIDisable != null)
			{
				DirectorGUI.m_OnGUIDisable();
			}
		}

		public static void UpdateLetterbox(float completion)
		{
			if (DirectorGUI.m_OnLetterboxGUI != null)
			{
				switch (0)
				{
				}
				DirectorGUI.m_OnLetterboxGUI(completion);
			}
		}

		public static void UpdateDissolve(UnityEngine.Texture texture, float completion)
		{
			if (DirectorGUI.m_OnCameraDissolve != null)
			{
				switch (0)
				{
				}
				DirectorGUI.m_OnCameraDissolve(texture, completion);
			}
		}

		public static void UpdateFade(Color color)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					DirectorGUI.m_OnScreenFadeGUI(color);
					return;
				}
				DirectorGUI.lastFadeColor = (color);
				if (DirectorGUI.m_OnScreenFadeGUI != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void UpdateSubtitles(string text, Color color)
		{
			if (DirectorGUI.m_OnSubtitlesGUI != null)
			{
				switch (0)
				{
				}
				DirectorGUI.m_OnSubtitlesGUI(text, color);
			}
		}

		public static void UpdateOverlayText(string text, Color color, float size, TextAnchor anchor, Vector2 pos)
		{
			if (DirectorGUI.m_OnTextOverlayGUI != null)
			{
				switch (0)
				{
				}
				DirectorGUI.m_OnTextOverlayGUI(text, color, size, anchor, pos);
			}
		}

		public static void UpdateOverlayImage(UnityEngine.Texture texture, Color color, Vector2 scale, Vector2 positionOffset)
		{
			if (DirectorGUI.m_OnImageOverlayGUI != null)
			{
				switch (0)
				{
				}
				DirectorGUI.m_OnImageOverlayGUI(texture, color, scale, positionOffset);
			}
		}
	}
}
