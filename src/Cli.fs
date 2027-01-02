module ASDFcalc.Cli

open System
open ASDFcalc.Domain

let help =
    "fibbo n: n번째 피보나치 수를 계산합니다.
fact n: 수 n의 팩토리얼을 계산합니다.
npr n r: n개 중 r개를 순서를 고려해서 배열하는 경우를 계산합니다.
ncr n r: n개 중 r개를 뽑는 경우를 계산합니다.
int_encode 1024/2048 msg: 숫자 msg를 RSA로 암호화하며, 이때 앞의 수는 공개키의 크기를 의미합니다.
int_decode 1024/2048 msg: 숫자 msg를 RSA로 복호화하며, 이때 앞의 수는 공개키의 크기를 의미합니다."

let private strToInt (n: string) : int option =
    match Int32.TryParse(n) with
    | true, v -> Some v
    | false, _ -> None // 안전하게 문자열을 숫자로 전환

let private strToKey (n: string) =
    match n with
    | "1024" -> Some Bit1024
    | "2048" -> Some Bit2048
    | _ -> None

let parseCommand (line: string) : commandList option =
    let cmdArray = line.Split(Array.empty<char>, StringSplitOptions.RemoveEmptyEntries)

    if cmdArray.Length = 0 then
        None
    else
        match cmdArray[0].ToLowerInvariant(), cmdArray with
        | "help", [| _ |] -> Some Help
        | "q", [| _ |] -> Some Quit
        | "fibbo", [| _; n |] -> strToInt n |> Option.map Fibbo
        | "fact", [| _; n |] -> strToInt n |> Option.map Fact
        | "npr", [| _; n; r |] ->
            match strToInt n, strToInt r with
            | Some nVal, Some rVal -> Some(Npr(nVal, rVal))
            | _ -> None
        | "ncr", [| _; n; r |] ->
            match strToInt n, strToInt r with
            | Some nVal, Some rVal -> Some(Ncr(nVal, rVal))
            | _ -> None
        | "intenc", [| _; key; msg |] ->
            match strToKey key, strToInt msg with
            | Some Bit1024, Some msgInt when msgInt < 1024 -> Some(Encode(Bit1024, msgInt))
            | Some Bit2048, Some msgInt when msgInt < 2048 -> Some(Encode(Bit2048, msgInt))
            | _ -> None
        | "intdec", [| _; key; msg |] ->
            match strToKey key, strToInt msg with
            | Some Bit1024, Some msgInt when msgInt < 1024 -> Some(Decode(Bit1024, msgInt))
            | Some Bit2048, Some msgInt when msgInt < 2048 -> Some(Decode(Bit2048, msgInt))
            | _ -> None
        | "prime", [| _; n |] -> strToInt n |> Option.map Prime
        | _ -> None

let execute (cmd: commandList) =
    match cmd with
    | Help -> printfn "%s" help
    | Fibbo n -> printfn "%O" (Funs.fibbo n)
    | Fact n -> printfn "%O" (Funs.fact n)
    | Npr(n, r) -> printfn "%O" (Funs.npr n r)
    | Ncr(n, r) -> printfn "%O" (Funs.ncr n r)
    | Encode(Bit1024, msg) -> printfn "%O" (Funs.modpow msg 5 1027)
    | Encode(Bit2048, msg) -> printfn "%O" (Funs.modpow msg 13 2049)
    | Decode(Bit1024, msg) -> printfn "%O" (Funs.modpow msg 749 1027)
    | Decode(Bit2048, msg) -> printfn "%O" (Funs.modpow msg 105 2049)
    | Prime n -> printfn "%b" (Funs.primeTest n)
    | Quit -> printfn "프로그램을 종료합니다."
