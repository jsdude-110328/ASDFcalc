module ASDFcalc.Funs

let rec fibbo (x: int) =
    match x with
    | n when n < 0 -> 0I
    | 1 -> 1I
    | 2 -> 2I
    | _ -> fibbo (x - 1) + fibbo (x - 2) // 피보나치 수열 연산

let rec fact (x: int) =
    match x with
    | n when n < 0 -> 0I
    | 0
    | 1 -> 1I
    | _ -> (bigint x) * fact (x - 1) // 팩토리얼 연산

let npr (n: int) (r: int) =
    if 0 <= r && r <= n then (fact n) / (fact (n - r)) else 0I // 수열 연산

let ncr (n: int) (r: int) = (npr n r) / (fact r)
// 조합 연산

let modpow (bse: int) (exp: int) (m: int) =
    let rec loop (foo: int) (bar: int) (result: bigint) =
        if bar = 0 then
            result
        else if bar > 0 then
            (loop foo (bar - 1) (bigint foo)) * result
        else
            0I

    (loop bse exp 1I) % (bigint m) // RSA 함수를 위한 헬퍼 함수

let num_rsa (enc_or_dec: string) (type_num: int) (message: int) =
    match (enc_or_dec, type_num) with
    | ("encode", 1024) -> modpow message 5 1027
    | ("encode", 2048) -> modpow message 13 2049
    | ("decode", 1024) -> modpow message 749 1027
    | ("decode", 2048) -> modpow message 105 2049
    | _ -> 0I // RSA 인코딩 및 디코딩용 함수
