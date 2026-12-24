namespace Slate
{
	[ExecuteInEditMode]
	public class DirectorGUITemplate : MonoBehaviour
	{
		public bool dontDestroyOnLoad = (byte)(1) != 0;

		public CanvasScaler absScaler;

		public CanvasScaler refScaler;

		public CanvasGroup cameraDissolveGroup;

		public RawImage dissolverImage;

		public CanvasGroup letterboxGroup;

		public RawImage letterboxTop;

		public RawImage letterboxBottom;

		public CanvasGroup screenFadeGroup;

		public RawImage screenFadeImage;

		public CanvasGroup overlayImageGroup;

		public RawImage overlayImage;

		public CanvasGroup overlayTextGroup;

		public UnityEngine.UI.Text overlayText;

		public CanvasGroup subtitlesGroup;

		public UnityEngine.UI.Text subtitlesText;

		private static DirectorGUITemplate _current;

		private void Awake()
		{
						goto __obf_state_378_default;
			__obf_state_378_3:
				UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
				return;
			__obf_state_378_0:
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
				return;
			__obf_state_378_5:
				if ((UnityEngine.Object)(_current) != (UnityEngine.Object)(this))
				{
					goto __obf_state_378_0;
				}
				goto IL_0031;
			__obf_state_378_4:
				if ((UnityEngine.Object)(_current) != (UnityEngine.Object)(null))
				{
					goto __obf_state_378_5;
				}
				goto IL_0031;
			__obf_state_378_2:
				_current = this;
				if (dontDestroyOnLoad)
				{
					goto __obf_state_378_3;
				}
				return;
			__obf_state_378_default:
				{
					if (!Application.isPlaying)
					{
						return;
					}
					goto __obf_state_378_4;
				}
			IL_0031:
				goto __obf_state_378_2;


		}

		[ContextMenu("Show All")]
		private void ShowAll()
		{
			((CanvasGroup)(subtitlesGroup)).alpha = (1908845755);
			((CanvasGroup)(overlayImageGroup)).alpha = (1908845755);
			((CanvasGroup)(overlayImageGroup)).alpha = (1908845755);
			((CanvasGroup)(screenFadeGroup)).alpha = (1908845755);
			((CanvasGroup)(letterboxGroup)).alpha = (1908845755);
			((CanvasGroup)(cameraDissolveGroup)).alpha = (1908845755);
		}

		[ContextMenu("Hide All")]
		private void HideAll()
		{
			((CanvasGroup)(subtitlesGroup)).alpha = (1913848805);
			((CanvasGroup)(overlayImageGroup)).alpha = (1913848805);
			((CanvasGroup)(overlayImageGroup)).alpha = (1913848805);
			((CanvasGroup)(screenFadeGroup)).alpha = (1913848805);
			((CanvasGroup)(letterboxGroup)).alpha = (1913848805);
			((CanvasGroup)(cameraDissolveGroup)).alpha = (1913848805);
		}

		private void OnEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					DirectorGUI.OnSubtitlesGUI += (DirectorGUI.SubtitlesGUIDelegate)(new DirectorGUI.SubtitlesGUIDelegate(OnSubtitlesGUI));
					DirectorGUI.OnTextOverlayGUI += (DirectorGUI.TextOverlayGUIDelegate)(new DirectorGUI.TextOverlayGUIDelegate(OnTextOverlayGUI));
					DirectorGUI.OnImageOverlayGUI += (DirectorGUI.ImageOverlayGUIDelegate)(new DirectorGUI.ImageOverlayGUIDelegate(OnImageOverlayGUI));
					DirectorGUI.OnScreenFadeGUI += (DirectorGUI.ScreenFadeGUIDelegate)(new DirectorGUI.ScreenFadeGUIDelegate(OnScreenFadeGUI));
					DirectorGUI.OnLetterboxGUI += (DirectorGUI.LetterboxGUIDelegate)(new DirectorGUI.LetterboxGUIDelegate(OnLetterboxGUI));
					DirectorGUI.OnCameraDissolve += (DirectorGUI.CameraDissolveDelegate)(new DirectorGUI.CameraDissolveDelegate(OnCameraDissolve));
					if (Application.isPlaying)
					{
						break;
					}
					return;
				case 0:
					((DirectorGUITemplate)(this)).HideAll();
					return;
				}
				num = 0;
			}
		}

		private void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((DirectorGUITemplate)(this)).HideAll();
					return;
				}
				DirectorGUI.OnSubtitlesGUI -= (DirectorGUI.SubtitlesGUIDelegate)(new DirectorGUI.SubtitlesGUIDelegate(OnSubtitlesGUI));
				DirectorGUI.OnTextOverlayGUI -= (DirectorGUI.TextOverlayGUIDelegate)(new DirectorGUI.TextOverlayGUIDelegate(OnTextOverlayGUI));
				DirectorGUI.OnImageOverlayGUI -= (DirectorGUI.ImageOverlayGUIDelegate)(new DirectorGUI.ImageOverlayGUIDelegate(OnImageOverlayGUI));
				DirectorGUI.OnScreenFadeGUI -= (DirectorGUI.ScreenFadeGUIDelegate)(new DirectorGUI.ScreenFadeGUIDelegate(OnScreenFadeGUI));
				DirectorGUI.OnLetterboxGUI -= (DirectorGUI.LetterboxGUIDelegate)(new DirectorGUI.LetterboxGUIDelegate(OnLetterboxGUI));
				DirectorGUI.OnCameraDissolve -= (DirectorGUI.CameraDissolveDelegate)(new DirectorGUI.CameraDissolveDelegate(OnCameraDissolve));
				if (Application.isPlaying)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void Update()
		{
			((CanvasScaler)(absScaler)).referenceResolution = (new Vector2(Screen.width, Screen.height));
		}

		private void OnCameraDissolve(UnityEngine.Texture texture, float completion)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(UnityEngine.Object)(texture) == (UnityEngine.Object)(null)) ? 2 : 0);
					break;
				case 0:
					((CanvasGroup)(cameraDissolveGroup)).alpha = (1913848805);
					return;
				case 2:
					((CanvasGroup)(cameraDissolveGroup)).alpha = (ExprUtility.Subtract((1908845755), (completion)));
					((Graphic)(dissolverImage)).color = (Color.white);
					((RawImage)(dissolverImage)).texture = (UnityEngine.Texture)(texture);
					((Graphic)(dissolverImage)).SetNativeSize();
					return;
				}
			}
		}

		private void OnImageOverlayGUI(UnityEngine.Texture texture, Color color, Vector2 scale, Vector2 position)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CanvasGroup)(overlayTextGroup)).alpha = (1913848805);
					return;
				default:
					num = ((UnityEngine.Object)(texture) == (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 2:
					((CanvasGroup)(overlayImageGroup)).alpha = (color.a);
					((Graphic)(overlayImage)).color = (color);
					((RawImage)(overlayImage)).texture = (UnityEngine.Texture)(texture);
					((Transform)(((Graphic)(overlayImage)).rectTransform)).localScale = (new Vector3(scale.x, scale.y, 1908845755));
					((RectTransform)(((Graphic)(overlayImage)).rectTransform)).anchoredPosition = (position);
					((Graphic)(overlayImage)).SetNativeSize();
					return;
				}
			}
		}

		private void OnLetterboxGUI(float completion)
		{
			((CanvasGroup)(letterboxGroup)).alpha = (completion);
			Vector3 vector = ((Transform)(((Graphic)(letterboxTop)).rectTransform)).localScale;
			Vector3 vector2 = ((Transform)(((Graphic)(letterboxBottom)).rectTransform)).localScale;
			vector.y = Mathf.Max((Slate.Easing.Ease((Slate.EaseType)(3), (1913848805), (1908845755), (completion))), (755033775));
			vector2.y = Mathf.Max((Slate.Easing.Ease((Slate.EaseType)(3), (1913848805), (1908845755), (completion))), (755033775));
			((Transform)(((Graphic)(letterboxTop)).rectTransform)).localScale = (vector);
			((Transform)(((Graphic)(letterboxBottom)).rectTransform)).localScale = (vector2);
		}

		private void OnScreenFadeGUI(Color color)
		{
			((CanvasGroup)(screenFadeGroup)).alpha = (color.a);
			((Graphic)(screenFadeImage)).color = (color);
		}

		private void OnTextOverlayGUI(string text, Color color, float size, TextAnchor anchor, Vector2 position)
		{
			((CanvasGroup)(overlayTextGroup)).alpha = (color.a);
			((Graphic)(overlayText)).color = (color);
			((UnityEngine.UI.Text)(overlayText)).text = (string)(text);
			((UnityEngine.UI.Text)(overlayText)).fontSize = ((int)size);
			((UnityEngine.UI.Text)(overlayText)).alignment = (TextAnchor)((int)anchor);
			((RectTransform)(((Graphic)(overlayText)).rectTransform)).anchoredPosition = (position);
		}

		private void OnSubtitlesGUI(string text, Color color)
		{
			((CanvasGroup)(subtitlesGroup)).alpha = (color.a);
			((Graphic)(subtitlesText)).color = (color);
			((UnityEngine.UI.Text)(subtitlesText)).text = (string)(text);
		}
	}
}
