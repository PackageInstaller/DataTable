using ProtoObject;

namespace Model;

public struct UserHead(ProtoObject.UserHead head)
{
	public int headId = head.HeadId;

	public int frameId = head.FrameId;

	public int cardId = head.ProfileCardId;

	public int bubbleId = head.ChatBubbleId;

	public int honorificId = head.HonorificId;

	public int loadingBorderId = head.LoadingBorderId;

	public int nameplateId = head.NameplateId;
}
