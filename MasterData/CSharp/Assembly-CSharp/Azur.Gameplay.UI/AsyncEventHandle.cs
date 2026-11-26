namespace Azur.Gameplay.UI;

public delegate void AsyncEventHandle(AsyncEventArgs args);
public delegate void AsyncEventHandle<T>(AsyncEventArgs<T> args);
