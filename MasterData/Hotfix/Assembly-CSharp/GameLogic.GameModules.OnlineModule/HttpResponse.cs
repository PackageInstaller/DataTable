using HttpProto;

namespace GameLogic.GameModules.OnlineModule;

public delegate void HttpResponse<T>(T body, string errorOrResult) where T : Proto_Base;
