namespace IQIGame.Onigao.Framework;

public interface ILinkedListNode
{
	ILinkedListNode Next { get; set; }

	ILinkedListNode Previous { get; set; }
}
