using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using Naninovel.UI;
using UnityEngine;
using UnityEngine.UI;

public class CUBookModeCustom : MonoBehaviour
{
	public enum BookStage
	{
		None,
		BookTip,
		BookFull,
		BookPool
	}

	private static readonly string _PATH_ICON_BG = "Naninovel/Backgrounds/BookIcon/";

	[Header("手册弹窗")]
	public GameObject uiObj_bookTip;

	public Image uiImage_icon;

	[Header("手册全屏")]
	public GameObject uiObj_bookFull;

	public Text uiText_info;

	[Header("手册池")]
	public GameObject uiObj_bookPools;

	public Text uiText_bookPollName;

	public Text uiText_bookPollInfo;

	public GameObject[] arrObj_books = new GameObject[3];

	public GameObject[] arrObj_booksSelect = new GameObject[3];

	public GameObject[] arrObj_booksUnSelect = new GameObject[3];

	public Image[] arrImage_bookIcons = new Image[3];

	[Header("模糊节点")]
	public GameObject uiObj_blur;

	public RawImage uiRawImage_blur;

	[Header("文字框自适应")]
	public RectTransform rect_fullScreen;

	public RectTransform rect_pool;

	public RectTransform rect_fullScreenText;

	public RectTransform rect_poolText;

	private GameData_Book _gameDataBook;

	private List<GameData_Book> _gotBooks = new List<GameData_Book>();

	private BookStage _bookStage;

	public BookStage NowBookStage => _bookStage;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Play__EnterCUBook>(CallBack_InitBook);
		Singleton<SignalManager>.Get().Subscribe<Signal_Play__EnterBookPoolMode>(CallBack_ShowBookPools);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Play__EnterCUBook>(CallBack_InitBook);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Play__EnterBookPoolMode>(CallBack_ShowBookPools);
	}

	private void Update()
	{
		if (_bookStage == BookStage.BookPool)
		{
			Vector2 sizeDelta = rect_poolText.sizeDelta;
			rect_pool.sizeDelta = new Vector2(rect_pool.sizeDelta.x, sizeDelta.y + 200f);
		}
		if (_bookStage == BookStage.BookFull)
		{
			Vector2 sizeDelta2 = rect_fullScreenText.sizeDelta;
			rect_fullScreen.sizeDelta = new Vector2(rect_fullScreen.sizeDelta.x, sizeDelta2.y + 200f);
		}
	}

	public void CB_CloseAnimEnd()
	{
		Singleton<SignalManager>.Get().Find<Signal_Play__RefreshDialogueBook>()?.Invoke(-1);
		_bookStage = BookStage.None;
		GetComponent<CUBookPanel>().Hide();
	}

	public void CB_ClickBook1()
	{
		SetBookBtn(0);
	}

	public void CB_ClickBook2()
	{
		SetBookBtn(1);
	}

	public void CB_ClickBook3()
	{
		SetBookBtn(2);
	}

	public void CB_ContinueBookFull()
	{
		SetBookFull();
	}

	private void CallBack_InitBook(int bookid)
	{
		if ((_gameDataBook = DataMisc.GetBookById(bookid)) != null)
		{
			SetBookTip();
			if (_gameDataBook.WaitTime != 0)
			{
				Invoke("SetBookFull", (float)_gameDataBook.WaitTime / 100f);
			}
		}
	}

	private void CallBack_ShowBookPools(List<GameData_Book> gameDataBooks)
	{
		SetBookStage(BookStage.BookPool);
		_gotBooks = gameDataBooks;
		if (_gotBooks == null || _gotBooks.Count == 0)
		{
			return;
		}
		for (int i = 0; i < arrObj_books.Length; i++)
		{
			if (i < _gotBooks.Count)
			{
				GLMisc.SetActive(arrObj_books[i], in_enable: true);
				if (_gotBooks.get_Item(i) != null)
				{
					arrImage_bookIcons[i].sprite = Singleton<AssetsManager>.Get().Load<Sprite>(_PATH_ICON_BG + _gotBooks.get_Item(i).Icon);
				}
			}
			else
			{
				GLMisc.SetActive(arrObj_books[i], in_enable: false);
			}
		}
		SetBookBtn(0);
	}

	private void SetBookTip()
	{
		if (_gameDataBook != null)
		{
			int result = 512;
			int result2 = 512;
			string[] array = _gameDataBook.iconSize.Split('_');
			if (array.Length == 2)
			{
				int.TryParse(array[0], out result);
				int.TryParse(array[1], out result2);
			}
			SetBookStage(BookStage.BookTip);
			Sprite sprite = Singleton<AssetsManager>.Get().Load<Sprite>(_PATH_ICON_BG + _gameDataBook.Icon);
			if (sprite == null)
			{
				GLMisc.SetActive(uiImage_icon, in_enable: false);
				return;
			}
			uiImage_icon.sprite = sprite;
			uiImage_icon.rectTransform.sizeDelta = new Vector2(result, result2);
		}
	}

	private void SetBookFull()
	{
		SetBookStage(BookStage.BookFull);
		uiText_info.text = _gameDataBook.Des;
	}

	private void SetBookStage(BookStage bookStage)
	{
		_bookStage = bookStage;
		GLMisc.SetActive(uiObj_bookTip, bookStage == BookStage.BookTip);
		GLMisc.SetActive(uiObj_bookFull, bookStage == BookStage.BookFull);
		GLMisc.SetActive(uiObj_bookPools, bookStage == BookStage.BookPool);
		if (bookStage != BookStage.BookTip)
		{
			GLMisc.SetActive(uiObj_blur, in_enable: true);
			Invoke("DoBlur", 0.1f);
		}
		else
		{
			GLMisc.SetActive(uiObj_blur, in_enable: false);
		}
	}

	private void SetBookBtn(int index)
	{
		for (int i = 0; i < arrObj_booksSelect.Length; i++)
		{
			GLMisc.SetActive(arrObj_booksSelect[i], i == index);
			GLMisc.SetActive(arrObj_booksUnSelect[i], i != index);
		}
		uiText_bookPollName.text = _gotBooks.get_Item(index).Name;
		uiText_bookPollInfo.text = _gotBooks.get_Item(index).Des2;
	}

	private void DoBlur()
	{
		if (MonoSingleton<NaniCameraMgr>.Valid())
		{
			Camera component = MonoSingleton<NaniCameraMgr>.Get().GetComponent<Camera>();
			if (component != null)
			{
				uiRawImage_blur.texture = GLMisc.GetNaniUIScreenShotTexture(2, component);
			}
		}
	}
}
