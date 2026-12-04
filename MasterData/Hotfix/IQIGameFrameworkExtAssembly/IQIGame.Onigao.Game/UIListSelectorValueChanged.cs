namespace IQIGame.Onigao.Game;

public delegate void UIListSelectorValueChanged<T>(int index, T node, bool isOn) where T : UIBaseNode;
