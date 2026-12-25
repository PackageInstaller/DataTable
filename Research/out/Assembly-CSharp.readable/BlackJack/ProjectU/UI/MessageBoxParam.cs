using System;

namespace BlackJack.ProjectU.UI;

public class MessageBoxParam
{
	public int id;

	public string titleStr;

	public string contentStr;

	public string btnContentStr1;

	public Action actionOnBtn1Clicked1;

	public string btnContentStr2;

	public Action actionOnBtn1Clicked2;

	public string btnContentStr3;

	public Action actionOnBtn1Clicked3;

	public string toggleContentStr;

	public Action<bool> actionOnToggleValueChanged;

	public MessageBoxShowingBtn showBtns;

	public bool canClose;

	public MessageBoxType messageBoxType;

	public bool scrollView;
}
