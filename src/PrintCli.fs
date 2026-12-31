module ASDFcalc.PrintCli

open ASDFcalc
open System

let str_to_int (n: string) : int option =
    match Int32.TryParse(n) with
    | true, v -> Some v
    | false, _ -> None // 안전하게 문자열을 숫자로 전환

let fibbo_fact (n: string) (funcs: string) =
    let n_int = str_to_int n

    match (n_int, funcs) with
    | (Some v, "fibbo") -> printfn "%O" (Funs.fibbo v)
    | (Some v, "fact") -> printfn "%O" (Funs.fact v)
    | _ -> printfn "피보나치 수열은 1번째 항부터, 팩토리얼은 0 이상부터 가능합니다."

let npr_ncr (n: string) (r: string) (funcs: string) =
    match (str_to_int n, str_to_int r, funcs) with
    | (Some foo, Some bar, "npr") -> printfn "%O" (Funs.npr foo bar)
    | (Some foo, Some bar, "ncr") -> printfn "%O" (Funs.ncr foo bar)
    | _ -> printfn "순열, 조합에서 n과 r 모두 음이 아닌 정수여야 합니다."

let rsa_intprint (msg: string) (typeTuple: string * string) =
    let int_msg = str_to_int msg

    match int_msg, typeTuple with
    | Some v, ("encode", "1024") when v < 1024 -> printfn "%O" (Funs.modpow v 5 1027)
    | Some v, ("encode", "2048") when v < 2048 -> printfn "%O" (Funs.modpow v 13 2049)
    | Some v, ("decode", "1024") when v < 1024 -> printfn "%O" (Funs.modpow v 749 1027)
    | Some v, ("decode", "2048") when v < 2048 -> printfn "%O" (Funs.modpow v 105 2049)
    | _ -> printfn "암호화할 수는 공개키보다 작거나 같아야 하며, 공개키는 1024나 2048이 가능합니다."
// 원래는 rsa 연산을 funs 함수에서 했지만 코딩의 편리함 위해 print시에 출력하는 것으로 변경.
